//using System.Text;
//using System.Text.Json;
//var apiKey = "";

////var apiKey = "YOUR_API_KEY";
//var url = "https://api.openai.com/v1/responses";

//using var client = new HttpClient();
//client.DefaultRequestHeaders.Add("Authorization", $"Bearer {apiKey}");

//double temperature = .2;      // Change this value  .1 to 2   , higer the value high will be creaticty
//double topP = 1.0;            // Keep 1.0 if using temperature
//int maxTokens = 500;

//var requestBody = new
//{
//    model = "gpt-4.1-mini",
//    input = "I have to submit report for my manager for Mobile prodduct can you do some research and create",
//    temperature = temperature,
//    top_p = topP,
//    max_output_tokens = maxTokens,

//};

//var json = JsonSerializer.Serialize(requestBody);

//var content = new StringContent(
//    json,
//    Encoding.UTF8,
//    "application/json");

//var response = await client.PostAsync(url, content);

//response.EnsureSuccessStatusCode();

//var responseString = await response.Content.ReadAsStringAsync();

//using JsonDocument doc = JsonDocument.Parse(responseString);

//string? output = doc.RootElement
//    .GetProperty("output")[0]
//    .GetProperty("content")[0]
//    .GetProperty("text")
//    .GetString();

//Console.WriteLine(output);



//===================================================
/*
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;

string apiKey = Environment.GetEnvironmentVariable("OPENAI_API_KEY")
    ?? throw new Exception("Please set OPENAI_API_KEY");

using var http = new HttpClient();

async Task<string> GenerateStory(float temperature)
{
    var requestData = new
    {
        model = "gpt-4.1-mini",
        input = "can you please tell me about india",
        temperature = temperature,
        max_output_tokens = 150
    };

    string json = JsonSerializer.Serialize(requestData);

    using var request = new HttpRequestMessage(
        HttpMethod.Post,
        "https://api.openai.com/v1/responses");

    request.Headers.Authorization =
        new AuthenticationHeaderValue("Bearer", apiKey);

    request.Content = new StringContent(
        json, Encoding.UTF8, "application/json");

    using var response = await http.SendAsync(request);

    string result = await response.Content.ReadAsStringAsync();

    response.EnsureSuccessStatusCode();

    using var document = JsonDocument.Parse(result);

    var output = new StringBuilder();

    foreach (var item in document.RootElement
                 .GetProperty("output").EnumerateArray())
    {
        if (item.TryGetProperty("content", out var content))
        {
            foreach (var part in content.EnumerateArray())
            {
                if (part.TryGetProperty("text", out var text))
                    output.Append(text.GetString());
            }
        }
    }

    return output.ToString();
}

// Run the same prompt with different temperatures
foreach (float temp in new float[] { 0.0f, 0.7f, 1.2f, 1.5f})
{
    Console.WriteLine($"\n========== TEMPERATURE: {temp} ==========");
    Console.WriteLine(await GenerateStory(temp));
}
*/



using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;

string apiKey = Environment.GetEnvironmentVariable("OPENAI_API_KEY")
    ?? throw new Exception("Please set OPENAI_API_KEY");

using var http = new HttpClient();

async Task<string> GenerateStory(float topP, int maxtoken)
{
    var requestData = new
    {
        model = "gpt-4.1-mini",
        instructions = "",
        input = "tell about india",
        top_p = topP,
        max_output_tokens = maxtoken
    };

    string json = JsonSerializer.Serialize(requestData);

    using var request = new HttpRequestMessage(
        HttpMethod.Post,
        "https://api.openai.com/v1/responses");

    request.Headers.Authorization =
        new AuthenticationHeaderValue("Bearer", apiKey);

    request.Content = new StringContent(
        json, Encoding.UTF8, "application/json");

    using var response = await http.SendAsync(request);

    string result = await response.Content.ReadAsStringAsync();

    response.EnsureSuccessStatusCode();

    using var document = JsonDocument.Parse(result);

    var output = new StringBuilder();

    foreach (var item in document.RootElement
                 .GetProperty("output").EnumerateArray())
    {
        if (item.TryGetProperty("content", out var content))
        {
            foreach (var part in content.EnumerateArray())
            {
                if (part.TryGetProperty("text", out var text))
                    output.Append(text.GetString());
            }
        }
    }

    return output.ToString();
}

Console.WriteLine(await GenerateStory(0.2f, 100));
Console.WriteLine(  "======FOR 200=====");

Console.WriteLine(await GenerateStory(0.5f, 200));
Console.WriteLine("======FOR 500=====");
Console.WriteLine(await GenerateStory(0.2f, 500));
Console.WriteLine("======FOR 1000=====");

Console.WriteLine(await GenerateStory(0.2f, 1000));
Console.WriteLine("======FOR 2000=====");

Console.WriteLine(await GenerateStory(1.0f, 2000));


