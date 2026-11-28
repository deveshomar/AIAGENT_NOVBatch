
#pragma warning disable OPENAI001

using OpenAI.Responses;

string apiKey = Environment.GetEnvironmentVariable("OPENAI_API_KEY")
    ?? throw new Exception("API key not found");

ResponsesClient client = new(apiKey);

// Stores the ID of the previous response
string? previousResponseId = "resp_0e5368244b1a870d006b029d46d09087d0a1d6b00df97b6aef";

Console.WriteLine("===== CHATGPT WITH MEMORY =====");
Console.WriteLine("Type 'exit' to stop.\n");

while (true)
{
    Console.Write("You: ");

    string? question = Console.ReadLine();

    if (question?.Equals("exit",
        StringComparison.OrdinalIgnoreCase) == true)
    {
        break;
    }

    if (string.IsNullOrWhiteSpace(question))
        continue;

    // Send question along with previous response ID
    var response = await client.CreateResponseAsync(
        "gpt-4.1-mini",
        question,
        previousResponseId
    );

    // Save current response ID for next question
    previousResponseId = response.Value.Id;

    Console.WriteLine("\nChatGPT: " +
        response.Value.GetOutputText());

    Console.WriteLine();
}

Console.WriteLine("Chat ended!");
