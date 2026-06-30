using OpenAI;
using OpenAI.Chat;
using System.ClientModel;
using System.Text.Json;
using CodeCrafters.ClaudeCode.Functions;

DotNetEnv.Env.Load();

if (args.Length < 2 || args[0] != "-p")
{
    throw new Exception("Usage: program -p <prompt>");
}

var prompt = args[1];

if (string.IsNullOrEmpty(prompt))
{
    throw new Exception("Prompt must not be empty");
}

var apiKey = Environment.GetEnvironmentVariable("OPENROUTER_API_KEY");
var baseUrl = Environment.GetEnvironmentVariable("OPENROUTER_BASE_URL") ?? "https://openrouter.ai/api/v1";
var modelName = Environment.GetEnvironmentVariable("OPENROUTER_MODEL_NAME") ?? "anthropic/claude-haiku-4.5";

if (string.IsNullOrEmpty(apiKey))
{
    throw new Exception("OPENROUTER_API_KEY is not set");
}

var options = new ChatCompletionOptions
{
    Tools =
    {
        ReadFileFunction.CreateToolDefinition()
    }
};

var client = new ChatClient(
    model: modelName,
    credential: new ApiKeyCredential(apiKey),
    options: new OpenAIClientOptions { Endpoint = new Uri(baseUrl) }
);


List<ChatMessage> chatHistory = [new UserChatMessage(prompt)];

// You can use print statements as follows for debugging, they'll be visible when running tests.
Console.Error.WriteLine("Logs from your program will appear here!");


while (true)
{
    ChatCompletion response = client.CompleteChat(
        chatHistory, options
    );
    
    chatHistory.Add(new AssistantChatMessage(response));
    
    if (response.FinishReason == ChatFinishReason.Stop)
    {
        if (response.Content != null && response.Content.Count > 0)
        {
            Console.WriteLine(response.Content[0].Text);
        }
        break;
    }
    
    if (response.ToolCalls.Count > 0)
    {
        var toolCalls = response.ToolCalls;

        foreach (var toolCall in toolCalls)
        {
            var functionArgs = toolCall.FunctionArguments.ToString();

            switch (toolCall.FunctionName)
            {
                case ReadFileFunction.FnName:
                    var output =ReadFileFunction.Execute(functionArgs);
                    chatHistory.Add(new ToolChatMessage(toolCall.Id, output));
                    break;
            }
        }
    }
    else
    {
        if (response.Content != null && response.Content.Count > 0)
        {
           Console.WriteLine(response.Content[0].Text);
        }
        
        break;
    }
    
}


