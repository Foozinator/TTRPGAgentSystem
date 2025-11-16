using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using TTRPGAgentSystem.Application;
using TTRPGAgentSystem.Domain.Messages;
using TTRPGAgentSystem.Domain.Participants;
using TTRPGAgentSystem.Domain.Pipeline;
using TTRPGAgentSystem.Domain.Services;
using TTRPGAgentSystem.Domain.Storage;
using TTRPGAgentSystem.Infrastructure.LLM;
using TTRPGAgentSystem.Infrastructure.Templates;
using TTRPGAgentSystem.Infrastructure.VectorDb;
using TTRPGAgentSystem.Presentation;

namespace TTRPGAgentSystem.Tests;

/// <summary>
/// Unit test for GM script execution pipeline.
/// Tests the complete flow of GM script processing including message triggering, script reading, and message publishing.
/// </summary>
public class GMScriptExecutionTest : IDisposable
{
    private readonly ServiceProvider _serviceProvider;
    private readonly string _testScriptPath;

    /// <summary>
    /// Initializes a new instance of the GMScriptExecutionTest class.
    /// Sets up the dependency injection container with all necessary services.
    /// </summary>
    public GMScriptExecutionTest()
    {
        // Create test script file
        _testScriptPath = Path.Combine(Path.GetTempPath(), $"gm-test-script-{Guid.NewGuid()}.txt");
        File.WriteAllText(_testScriptPath, @"Scene: The Tavern
You find yourselves in a cozy tavern called ""The Prancing Pony"". The air is filled with the smell of ale and roasted meat.

""Welcome, travelers! What brings you to our humble establishment?"" the bartender asks with a warm smile.

Scene: The Forest Path
After leaving the tavern, you travel along a winding forest path. The trees are tall and ancient.");

        // Build configuration
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                { "GMScript:ScriptPath", _testScriptPath },
                { "Anthropic:ApiKey", "test-key" },
                { "Anthropic:Model", "claude-3-5-sonnet-20241022" }
            })
            .Build();

        // Build service collection
        var services = new ServiceCollection();

        // Configuration
        services.AddSingleton<IConfiguration>(configuration);

        // Singleton services
        services.AddSingleton<IChatRoomService, ChatRoomService>();
        services.AddSingleton<IMessageStore, MessageStore>();
        services.AddSingleton<ISceneManager, SceneManager>();
        services.AddSingleton<IConsoleWriter, ConsoleWriter>();
        services.AddSingleton<IMessageFormatter, MessageFormatter>();

        // Transient services (domain services)
        services.AddTransient<IMemoryService, MemoryService>();
        services.AddTransient<ICharacterRepository, CharacterRepository>();
        services.AddTransient<IGuardrailChecker, GuardrailChecker>();
        services.AddTransient<ITokenEstimator, TokenEstimator>();

        // Infrastructure services
        services.AddHttpClient<IAnthropicClient, AnthropicClient>();
        services.AddSingleton<IVectorDbClient, VectorDbClient>();
        services.AddSingleton<IPromptTemplate, PromptTemplate>();

        // Console reader
        services.AddSingleton<IConsoleReader, ConsoleReader>();

        // Logging
        services.AddLogging(builder =>
        {
            builder.AddConsole();
            builder.SetMinimumLevel(LogLevel.Warning); // Reduce noise in tests
        });

        _serviceProvider = services.BuildServiceProvider();
    }

    /// <summary>
    /// Tests that GM script pipeline executes correctly when triggered by a PC message.
    /// </summary>
    [Fact]
    public async Task GMScriptPipeline_Executes_WhenTriggered()
    {
        // Arrange
        var chatRoomService = _serviceProvider.GetRequiredService<IChatRoomService>();
        var messageStore = _serviceProvider.GetRequiredService<IMessageStore>();
        var loggerFactory = _serviceProvider.GetRequiredService<ILoggerFactory>();
        var scriptPath = _testScriptPath;

        // Create GM script pipeline
        var pipeline = new GMScriptPipeline(
            chatRoomService,
            scriptPath,
            "GM",
            loggerFactory);

        // Create GM script service
        var gmService = new GMScriptService(chatRoomService, pipeline, loggerFactory.CreateLogger<GMScriptService>());
        await gmService.InitializeAsync();

        // Create a trigger message from a PC and publish it to the chat room
        var triggerMessage = new SpeechMessage("Hello, I'm ready to start!", "PC1");

        // Act: Publish the message to trigger GM script processing
        await chatRoomService.PublishMessageAsync(triggerMessage);

        // Wait a bit for async operations to complete (delay stage + processing)
        await Task.Delay(1500);

        // Assert: Verify that GM messages were published
        var query = new HistoryQuery
        {
            ParticipantId = "GM",
            ExcludePlaceholders = true,
            MaxResults = 10
        };

        var gmMessages = await messageStore.QueryAsync(query);
        
        // Should have at least one GM message (the first script line)
        Assert.NotEmpty(gmMessages);
        
        // Verify the first message is from GM and contains script content
        var firstGmMessage = gmMessages.FirstOrDefault(m => m.SenderId == "GM");
        Assert.NotNull(firstGmMessage);
        Assert.Contains("tavern", firstGmMessage.Content, StringComparison.OrdinalIgnoreCase);
    }

    /// <summary>
    /// Tests that GM script reads lines sequentially from the script file.
    /// </summary>
    [Fact]
    public async Task GMScriptPipeline_ReadsScriptLinesSequentially()
    {
        // Arrange
        var chatRoomService = _serviceProvider.GetRequiredService<IChatRoomService>();
        var messageStore = _serviceProvider.GetRequiredService<IMessageStore>();
        var loggerFactory = _serviceProvider.GetRequiredService<ILoggerFactory>();
        var scriptPath = _testScriptPath;

        var pipeline = new GMScriptPipeline(
            chatRoomService,
            scriptPath,
            "GM",
            loggerFactory);

        var gmService = new GMScriptService(chatRoomService, pipeline, loggerFactory.CreateLogger<GMScriptService>());
        await gmService.InitializeAsync();

        // Act: Trigger multiple times to read sequential lines by publishing messages
        var trigger1 = new SpeechMessage("First trigger", "PC1");
        await chatRoomService.PublishMessageAsync(trigger1);
        await Task.Delay(800); // Wait for delay stage + processing

        var trigger2 = new SpeechMessage("Second trigger", "PC1");
        await chatRoomService.PublishMessageAsync(trigger2);
        await Task.Delay(800);

        var trigger3 = new SpeechMessage("Third trigger", "PC1");
        await chatRoomService.PublishMessageAsync(trigger3);
        await Task.Delay(800);

        // Assert: Verify sequential script lines were read
        var query = new HistoryQuery
        {
            ParticipantId = "GM",
            ExcludePlaceholders = true,
            MaxResults = 10
        };

        var gmMessages = await messageStore.QueryAsync(query);
        
        // Should have multiple GM messages
        Assert.True(gmMessages.Count >= 2, $"Expected at least 2 GM messages, got {gmMessages.Count}");
        
        // First message should contain "tavern"
        var firstMessage = gmMessages.FirstOrDefault(m => m.Content.Contains("tavern", StringComparison.OrdinalIgnoreCase));
        Assert.NotNull(firstMessage);
        
        // Later messages should contain different content
        var laterMessages = gmMessages.Where(m => m.Id != firstMessage.Id).ToList();
        Assert.NotEmpty(laterMessages);
    }

    /// <summary>
    /// Tests that scene transitions are detected and processed correctly.
    /// </summary>
    [Fact]
    public async Task GMScriptPipeline_ProcessesSceneTransitions()
    {
        // Arrange
        var chatRoomService = _serviceProvider.GetRequiredService<IChatRoomService>();
        var messageStore = _serviceProvider.GetRequiredService<IMessageStore>();
        var sceneManager = _serviceProvider.GetRequiredService<ISceneManager>();
        var loggerFactory = _serviceProvider.GetRequiredService<ILoggerFactory>();
        var scriptPath = _testScriptPath;

        var pipeline = new GMScriptPipeline(
            chatRoomService,
            scriptPath,
            "GM",
            loggerFactory);

        var gmService = new GMScriptService(chatRoomService, pipeline, loggerFactory.CreateLogger<GMScriptService>());
        await gmService.InitializeAsync();

        // Subscribe to scene transitions
        Scene? transitionedScene = null;
        sceneManager.OnSceneTransition += (sender, e) =>
        {
            transitionedScene = e.NewScene;
        };

        // Act: Publish messages until we hit a scene transition
        var trigger = new SpeechMessage("Trigger scene", "PC1");
        await chatRoomService.PublishMessageAsync(trigger);
        await Task.Delay(800);

        // Process scene transition message if it exists
        var sceneMessages = await messageStore.QueryAsync(new HistoryQuery
        {
            MessageType = MessageType.System,
            MaxResults = 5
        });

        foreach (var msg in sceneMessages)
        {
            await sceneManager.ProcessMessageAsync(msg);
        }

        await Task.Delay(200);

        // Assert: Verify scene transition was detected
        var systemMessages = await messageStore.QueryAsync(new HistoryQuery
        {
            MessageType = MessageType.System,
            MaxResults = 10
        });

        var sceneTransitionMessages = systemMessages.Where(m => 
            m is SystemMessage sm && sm.EventType == "SceneTransition").ToList();
        
        // Should have at least one scene transition message
        Assert.NotEmpty(sceneTransitionMessages);
    }

    /// <summary>
    /// Tests that placeholder messages are skipped by the trigger detection stage.
    /// </summary>
    [Fact]
    public async Task GMScriptPipeline_SkipsPlaceholderMessages()
    {
        // Arrange
        var chatRoomService = _serviceProvider.GetRequiredService<IChatRoomService>();
        var messageStore = _serviceProvider.GetRequiredService<IMessageStore>();
        var loggerFactory = _serviceProvider.GetRequiredService<ILoggerFactory>();
        var scriptPath = _testScriptPath;

        var pipeline = new GMScriptPipeline(
            chatRoomService,
            scriptPath,
            "GM",
            loggerFactory);

        var gmService = new GMScriptService(chatRoomService, pipeline, loggerFactory.CreateLogger<GMScriptService>());
        await gmService.InitializeAsync();

        var initialGmMessageCount = (await messageStore.QueryAsync(new HistoryQuery { ParticipantId = "GM", ExcludePlaceholders = true })).Count;

        // Act: Publish a placeholder message
        var placeholderMessage = new PlaceholderMessage("thinking...", "PC1");
        await chatRoomService.PublishMessageAsync(placeholderMessage);
        await Task.Delay(800);

        // Assert: No new GM messages should be published (placeholder should be skipped)
        var finalGmMessageCount = (await messageStore.QueryAsync(new HistoryQuery { ParticipantId = "GM", ExcludePlaceholders = true })).Count;
        Assert.Equal(initialGmMessageCount, finalGmMessageCount);
    }

    /// <summary>
    /// Cleanup: Remove test script file.
    /// </summary>
    public void Dispose()
    {
        if (File.Exists(_testScriptPath))
        {
            File.Delete(_testScriptPath);
        }
        _serviceProvider?.Dispose();
    }
}

