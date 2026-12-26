
using Microsoft.Extensions.AI;
using MultiAgent_supervisior.Agents;
using MultiAgent_supervisior.Model;
using MultiAgent_supervisior.Router;
using OpenAI;
using System.ClientModel;
using System.ComponentModel;
using System.Text.Json;

// =====================================================
// STEP 1: CONFIGURE OPENAI
// =====================================================

string apiKey = "sk-proj-HFRDjN1gAnOeQsA";


string modelName = "gpt-4.1-mini";

IChatClient chatClient =
    new OpenAIClient(new ApiKeyCredential(apiKey))
        .GetChatClient(modelName)
        .AsIChatClient();

// =====================================================
// STEP 2: ENABLE AUTOMATIC TOOL INVOCATION
// Only specialist agents use this client.
// =====================================================

IChatClient specialistClient = chatClient
    .AsBuilder()
    .UseFunctionInvocation()
    .Build();

// =====================================================
// STEP 3: CREATE SPECIALIST AGENTS
// =====================================================

var hrAgent = new HRAgent(specialistClient);

var payrollAgent = new PayrollAgent(specialistClient);

var taxAgent = new TaxAgent(specialistClient);

var performanceAgent =
    new PerformanceAgent(specialistClient);

// =====================================================
// STEP 4: CREATE SUPERVISOR
// Supervisor uses the plain client, NOT function calling.
// =====================================================

var supervisor = new SupervisorAgent(chatClient);



// =====================================================
// STEP 6: USER INTERACTION
// =====================================================

while (true)
{
    Console.WriteLine();
    Console.Write("Enter query (exit to stop): ");

    string query = Console.ReadLine() ?? "";

    if (query.Equals("exit",
        StringComparison.OrdinalIgnoreCase))
        break;

    if (string.IsNullOrWhiteSpace(query))
        continue;

    try
    {
        // ---------------------------------------------
        // LLM CALL 1: SUPERVISOR AGENT
        // ---------------------------------------------

        Console.WriteLine("\n========== SUPERVISOR ==========");

        string supervisorJson =
            await supervisor.SelectAgentAsync(query);

        Console.WriteLine("\nSupervisor JSON:");
        Console.WriteLine(supervisorJson);

        // ---------------------------------------------
        // STEP 7: DESERIALIZE SUPERVISOR JSON
        // ---------------------------------------------

        var selection =
            JsonSerializer.Deserialize<AgentSelection>(
                supervisorJson,
                new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });

        if (selection == null ||
            string.IsNullOrWhiteSpace(selection.AgentName))
        {
            Console.WriteLine("Invalid supervisor response.");
            continue;
        }

        Console.WriteLine(
            $"\nSelected Agent: {selection.AgentName}");

        Console.WriteLine(
            $"Reason: {selection.Reason}");

        // ---------------------------------------------
        // STEP 8: MANUAL C# AGENT ROUTING
        // ---------------------------------------------

        Console.WriteLine("\n========== AGENT EXECUTION ==========");
       
        var router = new AgentRouter(
        hrAgent,
        payrollAgent,
        taxAgent,
        performanceAgent);

        string result = await router.ExecuteAsync(
            selection.AgentName,
            query);

        // ---------------------------------------------
        // STEP 9: FINAL RESPONSE
        // ---------------------------------------------

        Console.WriteLine("\n========== FINAL RESPONSE ==========");
        Console.WriteLine(result);
        Console.WriteLine("====================================");
    }
    catch (JsonException ex)
    {
        Console.WriteLine("Supervisor returned invalid JSON.");
        Console.WriteLine(ex.Message);
    }
    catch (Exception ex)
    {
        Console.WriteLine("ERROR: " + ex.Message);
    }
}
