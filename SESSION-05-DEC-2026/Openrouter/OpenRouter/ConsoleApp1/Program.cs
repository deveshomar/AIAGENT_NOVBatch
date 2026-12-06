using OpenRouter;
using System;
using System.Net.Sockets;
using System.Text;
using System.Text.Json;

var apiKey = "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";

var url = "https://openrouter.ai/api/v1/chat/completions";

using var client = new HttpClient();

client.DefaultRequestHeaders.Add("Authorization", $"Bearer {apiKey}");
client.DefaultRequestHeaders.Add("HTTP-Referer", "http://localhost");
client.DefaultRequestHeaders.Add("X-Title", "My C# Demo");

var request = new
{
    //model = "openai/gpt-4.1-mini",
    // model: "openrouter/auto",
   // model = "google/gemini-2.5-pro",
     model= "openrouter/auto",
    messages = new[]
    {
        new
        {
            role = "user",
            content=Prompttemplate.simplePrompt
          }
    },

    temperature = 0.7,
    top_p = 1.0,
    max_tokens = 200
};

var json = JsonSerializer.Serialize(request);

var response = await client.PostAsync(
    url,
    new StringContent(json, Encoding.UTF8, "application/json"));

var responseString = await response.Content.ReadAsStringAsync();

Console.WriteLine(responseString);

//openai / gpt - 4.1 - mini
//openai / gpt - 5
//anthropic / claude - sonnet - 4
//google / gemini - 2.5 - pro
//meta - llama / llama - 3.3 - 70b - instruct
//deepseek / deepseek - chat