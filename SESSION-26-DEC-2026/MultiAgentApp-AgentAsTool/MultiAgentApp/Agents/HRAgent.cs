using Microsoft.Extensions.AI;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MultiAgentApp.Agents
{

    public class HRAgent
    {
        private readonly IChatClient _client;

        public HRAgent(IChatClient client)
        {
            _client = client;
        }

        [Description("Get employee details using employee ID.")]
        public static string GetEmployeeDetails(int employeeId)
        {
            Console.WriteLine("    HR Tool: GetEmployeeDetails");

            if (employeeId != 123)
                return "Employee not found.";

            return """
            Employee ID: 123
            Name: Rahul Sharma
            Department: IT
            Designation: Software Engineer
            Email: rahul@company.com
        """;
        }

        [Description("Get employee leave balance.")]
        public static string GetLeaveBalance(int employeeId)
        {
            Console.WriteLine("    HR Tool: GetLeaveBalance");

            if (employeeId != 123)
                return "Employee not found.";

            return "Rahul Sharma has 15 leave days remaining.";
        }

        public async Task<string> AskAsync(string query)
        {
            Console.WriteLine("  HR Agent executing...");

            var options = new ChatOptions
            {
                Tools = new List<AITool>
            {
                AIFunctionFactory.Create(GetEmployeeDetails),
                AIFunctionFactory.Create(GetLeaveBalance)
            }
            };

            var messages = new List<ChatMessage>
        {
            new(ChatRole.System, "You are an HR specialist. Use HR tools to answer questions."),

            new(ChatRole.User, query)
        };

            var response = await _client.GetResponseAsync(messages, options);

            return response.Text;
        }
    }

}
