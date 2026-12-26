using Microsoft.Extensions.AI;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MultiAgentApp.Agents
{

    public class PerformanceAgent
    {
        private readonly IChatClient _client;

        public PerformanceAgent(IChatClient client)
        {
            _client = client;
        }

        [Description("Get employee performance rating.")]
        public static string GetPerformanceRating(int employeeId)
        {
            Console.WriteLine("    Performance Tool: GetPerformanceRating");

            if (employeeId != 123)
                return "Employee not found.";

            return """
                Employee: Rahul Sharma
                Performance Rating: 4.5 / 5
                Review Period: 2026
                Rating: Excellent
        """;
        }

        [Description("Get employee goals.")]
        public static string GetEmployeeGoals(int employeeId)
        {
            Console.WriteLine("    Performance Tool: GetEmployeeGoals");

            if (employeeId != 123)
                return "Employee not found.";

            return """
                Employee Goals:
                1. Complete Azure certification.
                2. Improve API performance.
                3. Mentor junior developers.
        """;
        }

        public async Task<string> AskAsync(string query)
        {
            Console.WriteLine("  Performance Agent executing...");

            var options = new ChatOptions
            {
                Tools = new List<AITool>
            {
                AIFunctionFactory.Create(GetPerformanceRating),
                AIFunctionFactory.Create(GetEmployeeGoals)
            }
            };

            var messages = new List<ChatMessage>
        {
            new(ChatRole.System,
                "You are a Performance specialist. Use performance tools to answer questions."),

            new(ChatRole.User, query)
        };

            var response = await _client.GetResponseAsync(
                messages, options);

            return response.Text;
        }
    }

}
