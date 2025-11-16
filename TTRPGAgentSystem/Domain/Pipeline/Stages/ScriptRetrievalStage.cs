using Microsoft.Extensions.Logging;
using TTRPGAgentSystem.Domain.Messages;

namespace TTRPGAgentSystem.Domain.Pipeline.Stages;

/// <summary>
/// Third stage of GMScriptPipeline: Reads next line from script file.
/// </summary>
public class ScriptRetrievalStage : PipelineStage
{
    private readonly string _scriptFilePath;
    private readonly ILogger<ScriptRetrievalStage> _logger;
    private int _currentLineIndex = 0;
    private readonly object _lock = new();

    /// <summary>
    /// Initializes a new instance of the ScriptRetrievalStage class.
    /// </summary>
    /// <param name="scriptFilePath">Path to the GM script file.</param>
    /// <param name="logger">Logger instance for diagnostic output.</param>
    public ScriptRetrievalStage(string scriptFilePath, ILogger<ScriptRetrievalStage> logger)
    {
        _scriptFilePath = scriptFilePath;
        _logger = logger;
    }

    /// <summary>
    /// Gets the name of this stage.
    /// </summary>
    public override string StageName => "ScriptRetrieval";

    /// <summary>
    /// Executes the stage: reads the next line from the script file.
    /// </summary>
    /// <param name="context">The pipeline context.</param>
    /// <returns>Success result with script content, or SkipRemaining if end of script.</returns>
    public override Task<StageResult> ExecuteAsync(PipelineContext context)
    {
        lock (_lock)
        {
            if (!File.Exists(_scriptFilePath))
            {
                _logger.LogError("Script file not found: {ScriptFilePath}", _scriptFilePath);
                return Task.FromResult(StageResult.SkipRemaining());
            }

            var lines = File.ReadAllLines(_scriptFilePath);
            
            if (_currentLineIndex >= lines.Length)
            {
                _logger.LogInformation("End of script reached");
                return Task.FromResult(StageResult.SkipRemaining());
            }

            var scriptLine = lines[_currentLineIndex].Trim();
            _currentLineIndex++;

            // Skip empty lines
            while (string.IsNullOrWhiteSpace(scriptLine) && _currentLineIndex < lines.Length)
            {
                scriptLine = lines[_currentLineIndex].Trim();
                _currentLineIndex++;
            }

            if (string.IsNullOrWhiteSpace(scriptLine))
            {
                return Task.FromResult(StageResult.SkipRemaining());
            }

            // Store script content in context
            context.StageData["ScriptContent"] = scriptLine;
            _logger.LogDebug("Retrieved script line {LineNumber}: {Content}", _currentLineIndex, scriptLine);

            return Task.FromResult(StageResult.Success());
        }
    }
}

