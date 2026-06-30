using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using OpenAI.Chat;
using System.Threading;

namespace CodeCrafters.ClaudeCode.Functions;

public static class BashFunction
{
    public const string FnName = "Bash";
    private const string FnDescription = "Execute a shell command";
    
    private class Arguments
    {
        public const string CommandArgumentName = "command";
        public const string CommandArgumentDescription = "The command to execute";
        public const string CommandArgumentType = "string";
        [Description(Arguments.CommandArgumentDescription)]
        [JsonPropertyName(CommandArgumentName)]
        public string Command { get; init; } = string.Empty;
    }
    
    public static ChatTool CreateToolDefinition()
    {
        var parameters = BinaryData.FromObjectAsJson(new
        {
            type = "object",
            properties = new Dictionary<string, object>
            {
                { 
                    Arguments.CommandArgumentName, new
                    {
                        type = Arguments.CommandArgumentType,
                        description = Arguments.CommandArgumentDescription
                    }
                }
            },
            required = new[] { Arguments.CommandArgumentName}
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
            var args =  JsonSerializer.Deserialize<Arguments>(functionArgs);
            
            if (args == null || string.IsNullOrWhiteSpace(args.Command))
            {
                return new ToolChatMessage(toolCall.Id,
                    $"Error: The '{Arguments.CommandArgumentName}' argument was missing or empty.");
            }
            
            var isWindows = RuntimeInformation.IsOSPlatform(OSPlatform.Windows);
            var command = args.Command;
            
            var processInfo = new ProcessStartInfo
            {
                FileName = isWindows ? "cmd.exe" : "/bin/bash",
                Arguments = isWindows ? $"/c {command}" : $"-c \"{command.Replace("\"", "\\\"")}\"",
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                UseShellExecute = false,
                CreateNoWindow = true,
                WorkingDirectory = Environment.CurrentDirectory 
            };

            using (var process = Process.Start(processInfo))
            {
                if (process == null)
                {
                    return new ToolChatMessage(toolCall.Id, "Error: Could not start the process.");
                }
                
                var output = await process.StandardOutput.ReadToEndAsync(cancellationToken: ct);
                var error = await process.StandardError.ReadToEndAsync(cancellationToken: ct);
                await process.WaitForExitAsync(cancellationToken: ct);

                var result = string.IsNullOrEmpty(error) ? output : error;
                
                return new ToolChatMessage(toolCall.Id, result);
            }
        }
        catch (Exception ex)
        {
            return new ToolChatMessage(toolCall.Id, $"Error writing to file: {ex.Message}");

        }
    }
}