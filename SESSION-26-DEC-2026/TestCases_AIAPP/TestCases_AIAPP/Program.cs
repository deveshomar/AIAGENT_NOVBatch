
using Microsoft.Extensions.AI;
using OpenAI;
using System.ClientModel;
using System.ComponentModel;
using System.Text.Json;

// 1. Create LLM Client
string apiKey = "sk-proj-QsA";

IChatClient client = new OpenAIClient(new ApiKeyCredential(apiKey))
    .GetChatClient("gpt-4.1-mini")
    .AsIChatClient()
    .AsBuilder()
    .UseFunctionInvocation()
    .Build();

// 2. Actual Tool Name
string actualToolName = "";

// 3. Define Tools

[Description("Generate and retrieve the salary slip for a specific employee. Use this tool when the user asks for a salary slip, payslip, monthly salary statement, or salary-related document. Requires the employee ID.")]
string GetSalarySlip(
    [Description("The unique employee ID for whom the salary slip needs to be generated.")]
    string empId)
{
    actualToolName = nameof(GetSalarySlip);
    return $"Salary slip generated for {empId}";
}

[Description("Retrieve the remaining leave balance of an employee. Use this tool when the user asks about available leaves, remaining leave days, or how many leaves they can take. Requires the employee ID.")]
string GetLeaveBalance(
    [Description("The unique employee ID whose remaining leave balance needs to be checked.")]
    string empId)
{
    actualToolName = nameof(GetLeaveBalance);
    return $"{empId} has 12 leave days remaining";
}

[Description("Retrieve the IT assets assigned to an employee. Use this tool when the user asks about their assigned laptop, monitor, desktop, keyboard, mouse, or other IT equipment. Requires the employee ID.")]
string GetITAsset(
    [Description("The unique employee ID whose assigned IT assets need to be retrieved.")]
    string empId)
{
    actualToolName = nameof(GetITAsset);
    return $"{empId} has Laptop and Monitor assigned";
}
// 4. Register Tools
var options = new ChatOptions
{
    Temperature = 0,
    Tools =
    [
        AIFunctionFactory.Create(GetSalarySlip),
        AIFunctionFactory.Create(GetLeaveBalance),
        AIFunctionFactory.Create(GetITAsset)
    ]
};

// 5. Load Test Cases
string filePath = "D:\\Sessions\\AIAGENT_NOVBATCH\\SESSION-26-DEC-2026\\TestCases_AIAPP\\TestCases_AIAPP\\Testing\\TestCases.json";

string json = File.ReadAllText(filePath);

var testData = JsonSerializer.Deserialize<TestData>(
    json,
    new JsonSerializerOptions
    {
        PropertyNameCaseInsensitive = true
    });

// 6. Execute Test Cases
foreach (var test in testData!.TestCases)
{
    actualToolName = "";

    Console.WriteLine($"\nRunning: {test.TestId}");
    Console.WriteLine($"Query: {test.Query}");

    var messages = new List<ChatMessage>
    {
        new(ChatRole.System, """
            You are an Employee Assistant.
            Use the appropriate registered tool for employee queries.
            Do not invent employee information.
            """),

        new(ChatRole.User, test.Query)
    };

    var response = await client.GetResponseAsync(messages, options);

    Console.WriteLine("LLM Response: " + response.Text);

    // Capture actual tool name
    test.ActualToolName = actualToolName;
}

// 7. Update Same JSON File
string updatedJson = JsonSerializer.Serialize(
    testData,
    new JsonSerializerOptions { WriteIndented = true });

File.WriteAllText(filePath, updatedJson);

// 8. Reload JSON
var finalData = JsonSerializer.Deserialize<TestData>(
    File.ReadAllText(filePath))!;

// 9. Compare Expected vs Actual
Console.WriteLine("\n========== TEST RESULTS ==========");

foreach (var test in finalData.TestCases)
{
    bool pass = test.ExpectedToolName == test.ActualToolName;

    Console.WriteLine(
        $"{test.TestId} | Expected: {test.ExpectedToolName} | Actual: {test.ActualToolName} | {(pass ? "PASS" : "FAIL")}");
}

// Models
public class TestCase
{
    public string TestId { get; set; } = "";
    public string Query { get; set; } = "";
    public string ExpectedToolName { get; set; } = "";
    public string ActualToolName { get; set; } = "";
}

public class TestData
{
    public List<TestCase> TestCases { get; set; } = new();
}
