
using OpenAI;
using OpenAI.Chat;
using System.ClientModel;
using System.Text.Json;

// ==========================================
// 1. CREATE OPENAI CLIENT
// ==========================================

string apiKey = "eQsA";

ChatClient client = new ChatClient(
    "gpt-4.1-mini",
    new ApiKeyCredential(apiKey)
);

// ==========================================
// 2. DEFINE TOOL JSON SCHEMAS
// ==========================================

string leaveSchema = """
{
  "type": "object",
  "properties": {
    "employeeId": {
      "type": "integer",
      "description": "Employee ID"
    }
  },
  "required": ["employeeId"]
}
""";

string salarySchema = """
{
  "type": "object",
  "properties": {
    "employeeId": {
      "type": "integer",
      "description": "Employee ID"
    }
  },
  "required": ["employeeId"]
}
""";

// ==========================================
// 3. CREATE CHAT TOOLS
// ==========================================

ChatTool leaveTool = ChatTool.CreateFunctionTool(
    functionName: "GetLeaveBalance",
    functionDescription: "Get employee leave balance",
    functionParameters: BinaryData.FromString(leaveSchema)
);

ChatTool salaryTool = ChatTool.CreateFunctionTool(
    functionName: "GetSalaryDetails",
    functionDescription: "Get employee salary details",
    functionParameters: BinaryData.FromString(salarySchema)
);

// ==========================================
// 4. REGISTER TOOLS
// ==========================================

ChatCompletionOptions options = new()
{
    Tools = { leaveTool, salaryTool }
};

// ==========================================
// 5. DISPLAY AVAILABLE TOOLS
// ==========================================

Console.WriteLine("\n========== AVAILABLE TOOLS ==========");

Console.WriteLine("Tool 1: GetLeaveBalance");
Console.WriteLine(leaveSchema);

Console.WriteLine("\nTool 2: GetSalaryDetails");
Console.WriteLine(salarySchema);

// ==========================================
// 6. ACCEPT USER QUERY
// ==========================================

Console.Write("\nEnter your query: ");

string query = Console.ReadLine() ?? "";

if (string.IsNullOrWhiteSpace(query))
{
    Console.WriteLine("Query cannot be empty.");
    return;
}

// ==========================================
// 7. SEND QUERY + TOOLS TO LLM
// ==========================================

Console.WriteLine("\n========== SENDING REQUEST TO LLM ==========");

ChatCompletion completion = client.CompleteChat(
    [new UserChatMessage(query)],
    options
);


// Log raw JSON
Console.WriteLine("RAW JSON RESPONSE:");
Console.WriteLine(System.Text.Json.JsonSerializer.Serialize(
    completion,
    new System.Text.Json.JsonSerializerOptions
    {
        WriteIndented = true
    }
));

// ==========================================
// 8. DISPLAY FINISH REASON
// ==========================================

Console.WriteLine("\n========== FIRST FINISH REASON ==========");

Console.WriteLine(completion.FinishReason);

// ==========================================
// 9. CHECK TOOL CALL RESPONSE
// ==========================================

if (completion.FinishReason == ChatFinishReason.ToolCalls)
{
    // Preserve the assistant tool-call message
    var finalMessages = new List<ChatMessage>
    {
        new UserChatMessage(query),
        new AssistantChatMessage(completion)
    };

    foreach (ChatToolCall toolCall in completion.ToolCalls)
    {
        // ======================================
        // 10. DISPLAY COMPLETE RAW TOOL JSON
        // ======================================

        using JsonDocument arguments =
            JsonDocument.Parse(
                toolCall.FunctionArguments.ToString()
            );

        var rawToolCall = new
        {
            id = toolCall.Id,
            type = "function",
            function = new
            {
                name = toolCall.FunctionName,
                arguments = arguments.RootElement
            }
        };

        Console.WriteLine("\n========== RAW TOOL CALL JSON ==========");

        Console.WriteLine(
            JsonSerializer.Serialize(
                rawToolCall,
                new JsonSerializerOptions
                {
                    WriteIndented = true
                }
            )
        );

        // ======================================
        // 11. EXTRACT JSON PARAMETERS
        // ======================================

        int employeeId =
            arguments.RootElement
                .GetProperty("employeeId")
                .GetInt32();

        Console.WriteLine("\nEmployee ID: " + employeeId);

        // ======================================
        // 12. EXECUTE ACTUAL C# METHOD
        // ======================================

        string result;

        switch (toolCall.FunctionName)
        {
            case "GetLeaveBalance":

                Console.WriteLine(
                    "\nExecuting C# Method: GetLeaveBalance"
                );

                result = GetLeaveBalance(employeeId);

                break;

            case "GetSalaryDetails":

                Console.WriteLine(
                    "\nExecuting C# Method: GetSalaryDetails"
                );

                result = GetSalaryDetails(employeeId);

                break;

            default:

                throw new InvalidOperationException(
                    "Unknown tool requested: " + toolCall.FunctionName
                );
        }

        // ======================================
        // 13. DISPLAY C# METHOD RESULT
        // ======================================

        Console.WriteLine("\n========== TOOL EXECUTION RESULT ==========");

        Console.WriteLine(result);

        // ======================================
        // 14. SEND TOOL RESULT BACK TO LLM
        // ======================================

        finalMessages.Add(
            new ToolChatMessage(toolCall.Id, result)
        );
    }

    // ==========================================
    // 15. GET FINAL LLM RESPONSE
    // ==========================================

    ChatCompletion finalCompletion =
        client.CompleteChat(finalMessages);

    // ==========================================
    // 16. DISPLAY FINAL FINISH REASON
    // ==========================================

    Console.WriteLine("\n========== FINAL FINISH REASON ==========");

    Console.WriteLine(finalCompletion.FinishReason);

    // ==========================================
    // 17. DISPLAY FINAL RESPONSE
    // ==========================================

    Console.WriteLine("\n========== FINAL LLM RESPONSE ==========");

    string finalResponse = string.Join(
        "",
        finalCompletion.Content.Select(x => x.Text)
    );

    Console.WriteLine(finalResponse);
}
else
{
    Console.WriteLine("\n========== NORMAL LLM RESPONSE ==========");

    Console.WriteLine(
        string.Join("", completion.Content.Select(x => x.Text))
    );
}

// ==========================================
// 18. ACTUAL C# BUSINESS METHODS
// ==========================================

static string GetLeaveBalance(int employeeId)
{
    Console.WriteLine("Inside GetLeaveBalance()");

    return $"Employee {employeeId} has 10 leave days remaining.";
}

static string GetSalaryDetails(int employeeId)
{
    Console.WriteLine("Inside GetSalaryDetails()");

    return $"Employee {employeeId} salary is INR 75000.";
}
