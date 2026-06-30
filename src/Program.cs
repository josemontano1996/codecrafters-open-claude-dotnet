using OpenAI;
using OpenAI.Chat;
using System.ClientModel;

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

var apiKey = Environment.GetEnvironmentVariable("OPENROUTER_API_KEY") ?? "ollama";
var baseUrl = Environment.GetEnvironmentVariable("OPENROUTER_BASE_URL") ?? "http://localhost:11434/v1";
var modelName = Environment.GetEnvironmentVariable("OPENROUTER_MODEL_NAME") ?? "lfm2.5-thinking";
if (string.IsNullOrEmpty(apiKey))
{
    throw new Exception("OPENROUTER_API_KEY is not set");
}

var options = new ChatCompletionOptions
{
    Tools =
    {
        ChatTool.CreateFunctionTool(
            functionName: "Read",
            functionDescription: "Read and return the contents of a file",
            functionParameters: BinaryData.FromString("""
                                                      {
                                                        "type": "object",
                                                        "properties": {
                                                          "file_path": {
                                                            "type": "string",
                                                            "description": "The path to the file to read"
                                                          }
                                                        },
                                                        "required": ["file_path"]
                                                      }
                                                      """)
            )
    }
};

var client = new ChatClient(
    model: modelName,
    credential: new ApiKeyCredential(apiKey),
    options: new OpenAIClientOptions { Endpoint = new Uri(baseUrl) }
);

ChatCompletion response = client.CompleteChat(
    [new UserChatMessage(prompt)], options
);

if (response.Content == null || response.Content.Count == 0)
{
    throw new Exception("No choices in response");
}

// You can use print statements as follows for debugging, they'll be visible when running tests.
Console.Error.WriteLine("Logs from your program will appear here!");

Console.WriteLine(response.Content[0].Text);
