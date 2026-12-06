
using Microsoft.Extensions.AI;
using Microsoft.Extensions.Configuration;
using OpenAI;
using System.ClientModel;

var configuration = new ConfigurationBuilder()
    .AddJsonFile("appsettings.json")
     .Build();

// Read configuration
string modelName = configuration["AI:ModelName"]!;
string apiKey = configuration["AI:ApiKey"]!;
string endpoint = configuration["AI:Endpoint"]!;

// Create IChatClient
IChatClient chatClient =
    new OpenAI.Chat.ChatClient(
        modelName,
        new ApiKeyCredential(apiKey),
        new OpenAIClientOptions
        {
            Endpoint = new Uri(endpoint)
        })
    .AsIChatClient();

// Conversation history
List<ChatMessage> messages = new()
{
    new(ChatRole.System,
        "You are a helpful AI assistant.")
};

// Chat loop
while (true)
{
    Console.Write("\nYou: ");

    string? input = Console.ReadLine();

    if (input?.ToLower() == "exit")
        break;

    messages.Add(new ChatMessage(ChatRole.User, input!));


       ChatResponse response =
        await chatClient.GetResponseAsync(messages);

    Console.WriteLine("\nAI: " + response.Text);

    messages.Add(new ChatMessage(ChatRole.Assistant, response.Text));
}
