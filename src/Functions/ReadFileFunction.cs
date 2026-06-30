using System.ComponentModel;
using System.Text.Json;
using System.Text.Json.Serialization;
using OpenAI.Chat;

namespace CodeCrafters.ClaudeCode.Functions;

public static class ReadFileFunction
{
    public const string FnName = "ReadFile";
    private const string FnDescription = "Reads the contents of a file";
    private const string FnFilePathArgumentName = "file_path";
    
    private class Arguments
    {
        [Description("The path to the file to read")]
        [JsonPropertyName(FnFilePathArgumentName)]
        public string FilePath { get; init; } = string.Empty;
    }
    
    public static ChatTool CreateToolDefinition()
    {
        var parameters = BinaryData.FromObjectAsJson(new
        {
            type = "object",
            properties = new Dictionary<string, object>
            {
                { 
                    FnFilePathArgumentName, new
                    {
                        type = "string",
                        description = "The path to the file to read"
                    }
                }
            },
            required = new[] { FnFilePathArgumentName}
        });
        
        return ChatTool.CreateFunctionTool(
            functionName: FnName,
            functionDescription: FnDescription,
            functionParameters: parameters
        );
    }

    public static string Execute(string functionArgs)
    {
        try
        {
            // 1. Safely deserialize using Arguments class
            var args = JsonSerializer.Deserialize<Arguments>(functionArgs);
            
            if (args == null || string.IsNullOrWhiteSpace(args.FilePath))
            {
                return $"Error: The '{FnFilePathArgumentName}' argument was missing or empty.";
            }

            // 2. Attempt the operation
            return File.ReadAllText(args.FilePath);
        }
        catch (JsonException)
        {
            return "Error: The model provided malformed or unparseable JSON arguments.";
        }
        catch (FileNotFoundException)
        {
            return "Error: The requested file could not be found. Please verify the path.";
        }
        catch (UnauthorizedAccessException)
        {
            return "Error: System denied permission to read this file.";
        }
        catch (Exception ex)
        {
            // Fallback for any other weird IO/System anomalies
            return $"Error reading file: {ex.Message}";
        }
    }
}