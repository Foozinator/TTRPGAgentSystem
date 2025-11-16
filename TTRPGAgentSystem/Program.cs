using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using TTRPGAgentSystem.Application;
using TTRPGAgentSystem.Domain.Participants;
using TTRPGAgentSystem.Domain.Pipeline;
using TTRPGAgentSystem.Domain.Services;
using TTRPGAgentSystem.Domain.Storage;
using TTRPGAgentSystem.Infrastructure.LLM;
using TTRPGAgentSystem.Infrastructure.Templates;
using TTRPGAgentSystem.Infrastructure.VectorDb;
using TTRPGAgentSystem.Presentation;
using TTRPGAgentSystem.Domain.Pipeline.Stages;

namespace TTRPGAgentSystem;

/// <summary>
/// Main entry point for the TTRPG Agent System console application.
/// </summary>
class Program
{
    static async Task Main(string[] args)
    {
        // Build configuration
        var configuration = new ConfigurationBuilder()
            .SetBasePath(Directory.GetCurrentDirectory())
            .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
            .AddEnvironmentVariables()
            .Build();

        // Build host
        var host = Host.CreateDefaultBuilder(args)
            .ConfigureServices((context, services) =>
            {
                // Configuration
                services.AddSingleton<IConfiguration>(configuration);

                // Singleton services
                services.AddSingleton<IChatRoomService, ChatRoomService>();
                services.AddSingleton<IMessageStore, MessageStore>();
                services.AddSingleton<ISceneManager, SceneManager>();
                services.AddSingleton<IConsoleWriter, ConsoleWriter>();
                services.AddSingleton<IMessageFormatter, MessageFormatter>();

                // Scoped services (participants)
                services.AddScoped<PCAgentService>(sp =>
                {
                    var characterId = configuration["PCAgent:CharacterId"] ?? "PC1";
                    var chatRoom = sp.GetRequiredService<IChatRoomService>();
                    var pipeline = sp.GetRequiredService<PCAgentPipeline>();
                    var logger = sp.GetRequiredService<ILogger<PCAgentService>>();
                    return new PCAgentService(characterId, chatRoom, pipeline, logger);
                });

                services.AddScoped<GMScriptService>(sp =>
                {
                    var chatRoom = sp.GetRequiredService<IChatRoomService>();
                    var scriptPath = configuration["GMScript:ScriptPath"] ?? "gm-script.txt";
                    var loggerFactory = sp.GetRequiredService<ILoggerFactory>();
                    var pipeline = new GMScriptPipeline(
                        chatRoom,
                        scriptPath,
                        "GM",
                        loggerFactory);
                    var logger = sp.GetRequiredService<ILogger<GMScriptService>>();
                    return new GMScriptService(chatRoom, pipeline, logger);
                });

                services.AddScoped<HumanParticipantService>(sp =>
                {
                    var chatRoom = sp.GetRequiredService<IChatRoomService>();
                    var pipeline = new HumanInputPipeline(
                        chatRoom,
                        sp.GetRequiredService<ILogger<HumanInputPipeline>>());
                    var logger = sp.GetRequiredService<ILogger<HumanParticipantService>>();
                    return new HumanParticipantService(chatRoom, pipeline, logger);
                });

                services.AddScoped<DiceRollerService>();

                // Transient services (domain services)
                services.AddTransient<IMemoryService, MemoryService>();
                services.AddTransient<ICharacterRepository, CharacterRepository>();
                services.AddTransient<IGuardrailChecker, GuardrailChecker>();
                services.AddTransient<ITokenEstimator, TokenEstimator>();

                // Transient pipeline stages
                services.AddTransient<MessageReceiptStage>();
                services.AddTransient<ContextAssemblyStage>();
                services.AddTransient<MemoryRetrievalStage>();
                services.AddTransient<CompressionCheckStage>();
                services.AddTransient<PromptBuildingStage>();
                services.AddTransient<LLMInvocationStage>();
                services.AddTransient<ResponseParsingStage>();
                services.AddTransient<ToolCoordinationStage>();
                services.AddTransient<ToolWaitStage>();
                services.AddTransient<GuardrailValidationStage>();
                services.AddTransient<MessagePublishingStage>();

                // PCAgentPipeline (scoped per character)
                services.AddScoped<PCAgentPipeline>(sp =>
                {
                    var chatRoom = sp.GetRequiredService<IChatRoomService>();
                    var messageStore = sp.GetRequiredService<IMessageStore>();
                    var tokenEstimator = sp.GetRequiredService<ITokenEstimator>();
                    var memoryService = sp.GetRequiredService<IMemoryService>();
                    var characterRepo = sp.GetRequiredService<ICharacterRepository>();
                    var promptTemplate = sp.GetRequiredService<IPromptTemplate>();
                    var llmClient = sp.GetRequiredService<IAnthropicClient>(); // Using IAnthropicClient interface for compatibility
                    var guardrailChecker = sp.GetRequiredService<IGuardrailChecker>();
                    var loggerFactory = sp.GetRequiredService<ILoggerFactory>();
                    return new PCAgentPipeline(
                        chatRoom,
                        messageStore,
                        tokenEstimator,
                        memoryService,
                        characterRepo,
                        promptTemplate,
                        llmClient,
                        guardrailChecker,
                        loggerFactory);
                });

                // Infrastructure services - Using Gemini instead of Anthropic
                services.AddHttpClient<IAnthropicClient, GeminiClient>();
                services.AddSingleton<IVectorDbClient, VectorDbClient>();
                services.AddSingleton<IPromptTemplate, PromptTemplate>();

                // Participant coordinator
                services.AddSingleton<IParticipantCoordinator, ParticipantCoordinator>();

                // Console reader
                services.AddSingleton<IConsoleReader, ConsoleReader>();
            })
            .ConfigureLogging(logging =>
            {
                logging.AddConsole();
                logging.SetMinimumLevel(LogLevel.Information);
            })
            .Build();

        var logger = host.Services.GetRequiredService<ILogger<Program>>();
        logger.LogInformation("TTRPG Agent System starting...");

        try
        {
            // Resolve and start services
            var chatRoomService = host.Services.GetRequiredService<IChatRoomService>();
            var participantCoordinator = host.Services.GetRequiredService<IParticipantCoordinator>();
            var consoleWriter = host.Services.GetRequiredService<IConsoleWriter>();
            var consoleReader = host.Services.GetRequiredService<IConsoleReader>();

            // Initialize participants
            await participantCoordinator.InitializeAllAsync();

            // Start console writer
            await consoleWriter.StartAsync();

            // For MVP: Start GMScriptService with test script, start single PCAgentService
            using (var scope = host.Services.CreateScope())
            {
                var gmScript = scope.ServiceProvider.GetRequiredService<GMScriptService>();
                await gmScript.InitializeAsync();

                var pcAgent = scope.ServiceProvider.GetRequiredService<PCAgentService>();
                await pcAgent.InitializeAsync();

                var diceRoller = scope.ServiceProvider.GetRequiredService<DiceRollerService>();
                await diceRoller.InitializeAsync();

                logger.LogInformation("All services initialized. System ready.");

                // Main loop: read input and process
                var cancellationTokenSource = new CancellationTokenSource();
                Console.CancelKeyPress += (sender, e) =>
                {
                    e.Cancel = true;
                    cancellationTokenSource.Cancel();
                };

                // Trigger initial GM script message
                var initialMessage = new Domain.Messages.SpeechMessage("Hello, adventurers! Session zero is prepped and ready for action!", "System");
                await chatRoomService.PublishMessageAsync(initialMessage);

                while (!cancellationTokenSource.Token.IsCancellationRequested)
                {
                    try
                    {
                        var input = await consoleReader.ReadInputAsync();
                        if (string.IsNullOrWhiteSpace(input))
                        {
                            continue;
                        }

                        if (consoleReader.TryParseCommand(input, out var command))
                        {
                            switch (command.Name)
                            {
                                case "exit":
                                case "quit":
                                    cancellationTokenSource.Cancel();
                                    break;
                                case "help":
                                    Console.WriteLine("Commands: /exit, /help");
                                    break;
                                default:
                                    Console.WriteLine($"Unknown command: {command.Name}");
                                    break;
                            }
                        }
                        else
                        {
                            // Send as human message
                            var humanService = scope.ServiceProvider.GetRequiredService<HumanParticipantService>();
                            await humanService.SendMessageAsync(input);
                        }
                    }
                    catch (Exception ex)
                    {
                        logger.LogError(ex, "Error in main loop");
                    }
                }
            }

            logger.LogInformation("TTRPG Agent System shutting down...");
        }
        catch (Exception ex)
        {
            logger.LogCritical(ex, "Fatal error in TTRPG Agent System");
            throw;
        }
    }
}
