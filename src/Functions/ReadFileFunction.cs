using System.ComponentModel;
using System.Text.Json;
using System.Text.Json.Serialization;
using OpenAI.Chat;

namespace CodeCrafters.ClaudeCode.Functions;

public static class ReadFileFunction
{
    public const string FnName = "ReadFile";
    private const string FnDescription = "Reads the contents of a file";
    
    private class Arguments
    {
        public const string FilePathArgumentName = "file_path";
        
        [Description("The path to the file to read")]
        [JsonPropertyName(FilePathArgumentName)]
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
                    Arguments.FilePathArgumentName, new
                    {
                        type = "string",
                        description = "The path to the file to read"
                    }
                }
            },
            required = new[] { Arguments.FilePathArgumentName }
        });
        
        return ChatTool.CreateFunctionTool(
            functionName: FnName,
            functionDescription: FnDescription,
            functionParameters: parameters
        );
    }

    public static async Task<ToolChatMessage> Execute(ChatToolCall toolCall, string functionArgs, CancellationToken ct)
    {
        try
        {
            // 1. Safely deserialize using Arguments class
            var args = JsonSerializer.Deserialize<Arguments>(functionArgs);
            
            if (args == null || string.IsNullOrWhiteSpace(args.FilePath))
            {
                return new ToolChatMessage(toolCall.Id, $"Error: The '{Arguments.FilePathArgumentName}' argument was missing or empty.");
            }

            // 2. Attempt the operation
            return new ToolChatMessage(toolCall.Id, await File.ReadAllTextAsync(args.FilePath, ct));
        }
        catch (Exception ex)
        {
            return new ToolChatMessage(toolCall.Id, $"Error reading file: {ex.Message}");

        }
    }
}