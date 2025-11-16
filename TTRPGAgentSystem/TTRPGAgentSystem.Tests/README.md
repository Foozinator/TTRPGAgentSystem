# GM Script Execution Tests

This test project contains unit tests for the GM script execution pipeline.

## Running the Tests

To run the tests, use one of the following commands:

```bash
# From the solution root directory
dotnet test

# Or specifically run the test project
dotnet test TTRPGAgentSystem.Tests/TTRPGAgentSystem.Tests.csproj

# Run a specific test
dotnet test --filter "FullyQualifiedName~GMScriptExecutionTest"
```

## Test Coverage

The `GMScriptExecutionTest` class includes the following test methods:

1. **GMScriptPipeline_Executes_WhenTriggered**: Tests that the GM script pipeline executes correctly when triggered by a PC message.

2. **GMScriptPipeline_ReadsScriptLinesSequentially**: Tests that GM script reads lines sequentially from the script file.

3. **GMScriptPipeline_ProcessesSceneTransitions**: Tests that scene transitions are detected and processed correctly.

4. **GMScriptPipeline_SkipsPlaceholderMessages**: Tests that placeholder messages are skipped by the trigger detection stage.

## Test Setup

Each test:
- Creates a temporary script file with test content
- Sets up a complete dependency injection container with all necessary services
- Initializes the GM script service and pipeline
- Executes the test scenario
- Verifies the expected behavior
- Cleans up temporary files

## Running Tests in Visual Studio

1. Open the solution in Visual Studio
2. Open Test Explorer (Test > Test Explorer)
3. Build the solution (Build > Build Solution)
4. Run all tests or select specific tests to run

## Running Tests from Command Line

From the repository root:

```bash
dotnet test
```

