using GenericAgents.Agent;
using GenericAgents.Tool;
using Microsoft.Extensions.AI;
using OpenAI;

var apiKey = "sk-proj-SHFRDjN1gAnOeQsA";

IChatClient client = new OpenAIClient(apiKey)
    .GetChatClient("gpt-4.1-mini")
    .AsIChatClient()
    .AsBuilder()
    .UseFunctionInvocation()
    .Build();

// Create tools
var employeeTools = new EmployeeTools();
// Create tools
var taxToolsData = new TaxTools();
// Create tools
var hrToolsdata = new HrTools();

var hrTools = new[]
{
    AIFunctionFactory.Create(hrToolsdata.GetLeaveBalance)
};

var empTools = new[]
{
    AIFunctionFactory.Create(employeeTools.GetSalaryDetails)
};

var taxTools = new[]
{
    AIFunctionFactory.Create(taxToolsData.GetTaxDetails)
};

// Create generic agents
var hrAgent = new GenericAgent( client,
    "HR Agent",
    "You are an HR specialist. Handle employee leave queries.",
    hrTools);



// Test HR Agent
var result = await hrAgent.AskLLMAsync(
    "What is the leave balance of EMP123?");

Console.WriteLine(result);


//var payrollAgent = new GenericAgent(
//    client,
//    "Payroll Agent",
//    "You are a Payroll specialist. Handle salary queries.",
//    empTools);

//var taxAgent = new GenericAgent(
//    client,
//    "Tax Agent",
//    "You are a Tax specialist. Handle employee tax queries.",
//    taxTools);