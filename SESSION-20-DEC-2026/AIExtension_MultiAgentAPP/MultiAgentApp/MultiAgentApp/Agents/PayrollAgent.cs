using Microsoft.Extensions.AI;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MultiAgentApp.Agents
{

    public class PayrollAgent
    {
        private readonly IChatClient _client;

        public PayrollAgent(IChatClient client)
        {
            _client = client;
        }

        [Description("Get employee salary details.")]
        public static string GetSalaryDetails(int employeeId)
        {
            Console.WriteLine("    Payroll Tool: GetSalaryDetails");

            if (employeeId != 123)
                return "Employee not found.";

            return "Employee Rahul Sharma salary is INR 75,000.";
        }

        [Description("Get employee salary slip for a month.")]
        public static string GetSalarySlip(
            int employeeId,
            string month)
        {
            Console.WriteLine("    Payroll Tool: GetSalarySlip");

            if (employeeId != 123)
                return "Employee not found.";

            return $"""
        Salary Slip
        Employee: Rahul Sharma
        Employee ID: 123
        Month: {month}
        Basic Salary: INR 50,000
        HRA: INR 15,000
        Other Allowances: INR 10,000
        Gross Salary: INR 75,000
        """;
        }

        public async Task<string> AskAsync(string query)
        {
            Console.WriteLine("  Payroll Agent executing...");

            var options = new ChatOptions
            {
                Tools = new List<AITool>
            {
                AIFunctionFactory.Create(GetSalaryDetails),
                AIFunctionFactory.Create(GetSalarySlip)
            }
            };

            var messages = new List<ChatMessage>
        {
            new(ChatRole.System,
                "You are a Payroll specialist. Use payroll tools to answer questions."),

            new(ChatRole.User, query)
        };

            var response = await _client.GetResponseAsync(
                messages, options);

            return response.Text;
        }
    }

}
