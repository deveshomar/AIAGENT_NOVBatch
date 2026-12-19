
using Microsoft.Extensions.AI;
using OpenAI;
using System.ComponentModel;
using System.ClientModel;

// ============================================
// STEP 1: Configure OpenAI
// ============================================

// Set OPENAI_API_KEY as an environment variable.
// Do not hardcode API keys in source code.

string apiKey =
    "sk-proj-bSHFRDjN1gAnOeQsA";

string modelName = "gpt-4.1-mini";

EmployeeDataStore.Load();
// ============================================
// STEP 2: Create IChatClient
// ============================================

IChatClient chatClient =
    new OpenAIClient(new ApiKeyCredential(apiKey))
        .GetChatClient(modelName)
        .AsIChatClient();

// ============================================
// STEP 3: Enable automatic function invocation
// ============================================

chatClient = chatClient
    .AsBuilder()
    .UseFunctionInvocation()
    .Build();

// ============================================
// STEP 4: Define available tools
// ============================================

var tools = new List<AITool>
{
    AIFunctionFactory.Create(EmployeeDataTools.GetLeaveBalance),
    AIFunctionFactory.Create(EmployeeDataTools.GetSalaryDetails),
    AIFunctionFactory.Create(EmployeeDataTools.GetEmployeeDetails)
};

// ============================================
// STEP 5: Configure ChatOptions
// ============================================

var options = new ChatOptions
{
    Tools = tools
};

// ============================================
// STEP 6: Initialize conversation memory
// ============================================

List<ChatMessage> history = new();

history.Add(
    new ChatMessage(
        ChatRole.System,
        "You are a helpful employee assistant."
    )
);

// ============================================
// STEP 7: Initialize token counters
// ============================================

long totalInputTokens = 0;
long totalOutputTokens = 0;
long totalTokens = 0;

// ============================================
// STEP 8: Accept dynamic user queries
// ============================================

while (true)
{
    Console.WriteLine();
    Console.Write("Enter your query (/reset or exit): ");

    string query = Console.ReadLine() ?? "";

    if (query.Equals("exit",
        StringComparison.OrdinalIgnoreCase))
    {
        break;
    }

    if (string.IsNullOrWhiteSpace(query))
        continue;

    // Reset conversation memory
    if (query.Equals("/reset",
        StringComparison.OrdinalIgnoreCase))
    {
        history.Clear();

        history.Add(
            new ChatMessage(
                ChatRole.System,
                "You are a helpful employee assistant."
            )
        );

        Console.WriteLine("\nConversation memory cleared.");
        continue;
    }

    try
    {
        // ============================================
        // STEP 9: Add user query to memory
        // ============================================

        history.Add(
            new ChatMessage(ChatRole.User, query)
        );

        Console.WriteLine("\nSending query to LLM...");

        // ============================================
        // STEP 10: Send complete history + tools
        // ============================================

        var response = await chatClient.GetResponseAsync(
            history,
            options
        );

        // ============================================
        // STEP 11: Save AI response into memory
        // ============================================

        history.AddRange(response.Messages);

        // ============================================
        // STEP 12: Display final response
        // ============================================

        Console.WriteLine("\nAI RESPONSE:");
        Console.WriteLine(response.Text);

        // ============================================
        // STEP 13: Read token usage
        // ============================================

        var usage = response.Usage;

        long inputTokens =
            usage?.InputTokenCount ?? 0;

        long outputTokens =
            usage?.OutputTokenCount ?? 0;

        long requestTokens =
            usage?.TotalTokenCount
            ?? inputTokens + outputTokens;

        // ============================================
        // STEP 14: Maintain cumulative token usage
        // ============================================

        totalInputTokens += inputTokens;
        totalOutputTokens += outputTokens;
        totalTokens += requestTokens;

        // ============================================
        // STEP 15: Display token information
        // ============================================

        Console.WriteLine("\n========== TOKEN USAGE ==========");

        Console.WriteLine(
            $"Input Tokens  : {inputTokens}");

        Console.WriteLine(
            $"Output Tokens : {outputTokens}");

        Console.WriteLine(
            $"Total Tokens  : {requestTokens}");

        Console.WriteLine("\n========== SESSION TOTAL ==========");

        Console.WriteLine(
            $"Total Input Tokens  : {totalInputTokens}");

        Console.WriteLine(
            $"Total Output Tokens : {totalOutputTokens}");

        Console.WriteLine(
            $"Total Tokens        : {totalTokens}");

        Console.WriteLine("\n=================================");

        Console.WriteLine(
            $"Memory Messages: {history.Count}");
    }
    catch (Exception ex)
    {
        Console.WriteLine("\nERROR:");
        Console.WriteLine(ex.Message);
    }
}


/*
// ============================================
// STEP 16: C# Business Methods / Tools
// ============================================

public static class EmployeeTools
{
    [Description("Get the leave balance of an employee using employee ID.")]
    public static string GetLeaveBalance(
        [Description("Employee ID")] int employeeId)
    {
        Console.WriteLine(
            "\nC# Method Executed: GetLeaveBalance");

        Console.WriteLine($"Employee ID: {employeeId}");

        return $"Employee {employeeId} has 10 leave days remaining.";
    }

    [Description("Get the salary details of an employee using employee ID.")]
    public static string GetSalaryDetails(
        [Description("Employee ID")] int employeeId)
    {
        Console.WriteLine(
            "\nC# Method Executed: GetSalaryDetails");

        Console.WriteLine($"Employee ID: {employeeId}");

        if (employeeId == 123)
            return $"Employee {employeeId} salary is INR 75,000.";

        return "Record not found for this emp!!";
    }

    [Description("Get the basic details of an employee using employee ID.")]
    public static string GetEmployeeDetails(
        [Description("Employee ID")] int employeeId)
    {
        Console.WriteLine(
            "\nC# Method Executed: GetEmployeeDetails");

        Console.WriteLine($"Employee ID: {employeeId}");

        if (employeeId == 123)
        {
            return $"Employee ID: {employeeId}, Name: Rahul Sharma, Department: IT, Designation: Software Engineer.";
        }

        return "Emp not found!! try again";
    }
}

/*/