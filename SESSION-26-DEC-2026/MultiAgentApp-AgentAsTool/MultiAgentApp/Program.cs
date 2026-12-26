
using Microsoft.Extensions.AI;
using MultiAgentApp.Agents;
using OpenAI;
using System.ClientModel;
using System.ComponentModel;

// =============================================
// STEP 1: CREATE LLM CLIENT
// =============================================

string apiKey =
    "sk-proj-FRDjN1gAnOeQsA";


string modelName = "gpt-4.1-mini";

IChatClient chatClient =
    new OpenAIClient(new ApiKeyCredential(apiKey))
        .GetChatClient(modelName)
        .AsIChatClient();

// Enable automatic tool execution
chatClient = chatClient
    .AsBuilder()
    .UseFunctionInvocation()
    .Build();

// =============================================
// STEP 2: CREATE SPECIALIST AGENTS
// =============================================

var hrAgent = new HRAgent(chatClient);

var payrollAgent = new PayrollAgent(chatClient);

var taxAgent = new TaxAgent(chatClient);

var performanceAgent =new PerformanceAgent(chatClient);

// =============================================
// STEP 3: CREATE SUPERVISOR AGENT
// =============================================

var supervisor = new SupervisorAgent(
    chatClient,
    hrAgent,
    payrollAgent,
    taxAgent,
    performanceAgent
);

// =============================================
// STEP 4: USER INTERACTION
// =============================================

while (true)
{
    Console.WriteLine();
    Console.Write("Ask Employee Assistant: ");

    string query = Console.ReadLine() ?? "";

    if (query.Equals("exit",
        StringComparison.OrdinalIgnoreCase))
        break;

    if (string.IsNullOrWhiteSpace(query))
        continue;

    try
    {
        Console.WriteLine("\nSupervisor processing...");

        string result = await supervisor.AskAsync(query);

        Console.WriteLine("\n========== FINAL RESPONSE ==========");
        Console.WriteLine(result);
        Console.WriteLine("====================================");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"ERROR: {ex.Message}");
    }
}
