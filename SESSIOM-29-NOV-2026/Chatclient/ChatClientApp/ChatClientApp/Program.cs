
using OpenAI.Chat;

string apiKey = Environment.GetEnvironmentVariable("OPENAI_API_KEY")
    ?? throw new Exception("API Key not found");

ChatClient client = new(
    model: "gpt-4o-mini",
    apiKey: apiKey
);

// Maintain conversation history
List<ChatMessage> messages = new()
{
    new SystemChatMessage(
        "You are a helpful C# programming teacher."
    )
};

ChatCompletionOptions options = new()
{
    MaxOutputTokenCount = 500,
 
};

Console.WriteLine("Chat Started! Type 'exit' to stop.");
Console.WriteLine("--------------------------------------");

while (true)
{
    // Get user input
    Console.Write("\nYou: ");
    string? input = Console.ReadLine();

    if (string.IsNullOrWhiteSpace(input))
        continue;

    if (input.Equals("exit", StringComparison.OrdinalIgnoreCase))
        break;

    // Add user message to history
    messages.Add(new UserChatMessage(input));

    // Call OpenAI
    ChatCompletion completion =
        await client.CompleteChatAsync(messages, options);

    // Display assistant response
    string response = completion.Content[0].Text;

    Console.WriteLine("\nAssistant: " + response);

    // Add assistant response to history
    messages.Add(new AssistantChatMessage(completion));
}

Console.WriteLine("\nChat ended!");
