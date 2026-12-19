using Microsoft.Extensions.AI;
using OpenAI;
using System.ComponentModel;
using System.ClientModel;

// ============================================
// STEP 1: Configure OpenAI
// ============================================

string apiKey = "sk-proj-FRDjN1gAnOeQsA";
string modelName = "gpt-4.1-mini";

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
    AIFunctionFactory.Create(EmployeeTools.GetLeaveBalance),
    AIFunctionFactory.Create(EmployeeTools.GetSalaryDetails),
    AIFunctionFactory.Create(EmployeeTools.GetEmployeeDetails)
};

// ============================================
// STEP 5: Configure ChatOptions
// ============================================

var options = new ChatOptions
{
    Tools = tools
    //sending tools to llm
};

// ============================================
// STEP 6: Accept dynamic user queries
// ============================================

while (true)
{
    Console.WriteLine();
    Console.Write("Enter your query (exit to stop): ");

    string query = Console.ReadLine() ?? "";

    if (query.Equals("exit",
        StringComparison.OrdinalIgnoreCase))
    {
        break;
    }

    if (string.IsNullOrWhiteSpace(query))
        continue;

    try
    {
        Console.WriteLine("\nSending query to LLM...");

        // ============================================
        // STEP 7: Send query and tools to LLM
        // ============================================

        var response = await chatClient.GetResponseAsync(
            query,
            options
        );

        // ============================================
        // STEP 8: Display final response
        // ============================================

        Console.WriteLine("\nAI RESPONSE:");
        Console.WriteLine(response.Text);
    }
    catch (Exception ex)
    {
        Console.WriteLine("\nERROR:");
        Console.WriteLine(ex.Message);
    }
}

// ============================================
// STEP 9: C# Business Methods / Tools
// ============================================

public static class EmployeeTools
{
    [Description("Get the leave balance of an employee using employee ID.")]
    public static string GetLeaveBalance([Description("Employee ID")] int employeeId)
    {
        Console.WriteLine("\nC# Method Executed: GetLeaveBalance");

        Console.WriteLine($"Employee ID: {employeeId}");
        if(employeeId == 123)
        {
           return $"Employee {employeeId} has 10 leave days remaining.";
        }else

            return $"no emp details found";
    }

    [Description("Get the salary details of an employee using employee ID.")]
    public static string GetSalaryDetails([Description("Employee ID")] int employeeId)
    {
        Console.WriteLine("\nC# Method Executed: GetSalaryDetails");

        Console.WriteLine($"Employee ID: {employeeId}");


        if (employeeId == 123)
            return $"Employee {employeeId} salary is INR 75,000.";
        else
            return "Record not found for this emp!!";

    }

    [Description("Get the basic details of an employee using employee ID.")]
    public static string GetEmployeeDetails( [Description("Employee ID")] int employeeId)
    {
        Console.WriteLine("\nC# Method Executed: GetEmployeeDetails");

        Console.WriteLine( $"Employee ID: {employeeId}");

        if (employeeId == 123)
        {

            return $"Employee ID: {employeeId}, Name: Rahul Sharma, Department: IT, Designation: Software Engineer.";
        }

        else
        {
            return "Emp not found!! try again";


        }
    }
}
