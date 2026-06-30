using System.ComponentModel;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using OpenAI.Chat;
using System.Threading;

namespace CodeCrafters.ClaudeCode.Functions;

public static class WriteFileFunction
{
    public const string FnName = "WriteFile";
    private const string FnDescription = "Write content to a file";
    
    private class Arguments
    {
        public const string FilePathArgumentName = "file_path";
        public const string FilePathArgumentDescription = "The path to the file to write to";
        public const string FilePathArgumentType = "string";
        [Description(Arguments.FilePathArgumentDescription)]
        [JsonPropertyName(FilePathArgumentName)]
        public string FilePath { get; init; } = string.Empty;
        
        public const string ContentArgumentName = "content";
        public const string ContentArgumentDescription = "The content to write";
        public const string ContentArgumentType = "string";
        [Description(Arguments.ContentArgumentDescription)]
        [JsonPropertyName(ContentArgumentName)]
        public string Content { get; init; } = string.Empty;
        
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
                        type = Arguments.FilePathArgumentType,
                        description = Arguments.FilePathArgumentDescription
                    }
                },
                {
                    Arguments.ContentArgumentName, new
                    {
                        type = Arguments.ContentArgumentType,
                        description = Arguments.ContentArgumentDescription
                    }
                }
            },
            required = new[] { Arguments.FilePathArgumentName, Arguments.ContentArgumentName }
        });
        
        return ChatTool.CreateFunctionTool(
            functionName: FnName,
            functionDescription: FnDescription,
            functionParameters: parameters
        );
    }

    public static async Task<ToolChatMessage> Execute(ChatToolCall toolCall,string functionArgs, CancellationToken ct)
    {
        try
        {
            // 1. Safely deserialize using Arguments class
            var args =  JsonSerializer.Deserialize<Arguments>(functionArgs);
            
            if (args == null || string.IsNullOrWhiteSpace(args.FilePath))
            {
                return new ToolChatMessage(toolCall.Id,
                    $"Error: The '{Arguments.FilePathArgumentName}' argument was missing or empty.");
            }
            
            var directoryPath = Path.GetDirectoryName(args.FilePath);

            if (!string.IsNullOrEmpty(directoryPath))
            {
                Directory.CreateDirectory(directoryPath);
            }
            
            // 2. Attempt the operation
            await File.WriteAllTextAsync(args.FilePath, args.Content, cancellationToken: ct);
            
            return new ToolChatMessage(toolCall.Id, await File.ReadAllTextAsync(args.FilePath, cancellationToken: ct));
        }
        catch (Exception ex)
        {
            return new ToolChatMessage(toolCall.Id, $"Error writing to file: {ex.Message}");

        }
    }
}