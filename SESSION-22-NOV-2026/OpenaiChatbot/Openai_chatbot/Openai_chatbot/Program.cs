



#pragma warning disable OPENAI001

using OpenAI.Responses;

string apiKey = Environment.GetEnvironmentVariable("OPENAI_API_KEY")
    ?? throw new Exception("API key not found");

// Create Response Client
ResponsesClient client = new(apiKey);
//var url = "https://api.openai.com/v1/responses";

Console.WriteLine("===== MY CHATGPT BOT =====");
Console.WriteLine("Type 'exit' to stop.\n");

while (true)
{
    Console.Write("You: ");

    string? question = Console.ReadLine();

    // Exit condition
    if (question?.ToLower() == "exit")
    {
        Console.WriteLine("Chat ended!");
        break;
    }

    // Ignore empty input
    if (string.IsNullOrWhiteSpace(question))
        continue;

    // Call OpenAI
    var response = await client.CreateResponseAsync(
        "gpt-4.1-mini",
        question
    );

    // Display AI response
    Console.WriteLine("\nChatGPT: " +
        response.Value.GetOutputText());

    Console.WriteLine();
}

