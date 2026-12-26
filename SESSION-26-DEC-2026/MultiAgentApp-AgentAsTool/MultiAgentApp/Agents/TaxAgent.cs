using Microsoft.Extensions.AI;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MultiAgentApp.Agents
{

    public class TaxAgent
    {
        private readonly IChatClient _client;

        public TaxAgent(IChatClient client)
        {
            _client = client;
        }

        [Description("Get employee tax information.")]
        public static string GetTaxDetails(int employeeId)
        {
            Console.WriteLine("    Tax Tool: GetTaxDetails");

            if (employeeId != 123)
                return "Employee not found.";

            return """
        Employee: Rahul Sharma
        Financial Year: 2026-27
        Tax Regime: New Regime
        Annual Taxable Income: INR 9,00,000
        Tax Deducted: INR 0 (demo data)
        """;
        }

        [Description("Get employee tax declaration.")]
        public static string GetTaxDeclaration(int employeeId)
        {
            Console.WriteLine("    Tax Tool: GetTaxDeclaration");

            if (employeeId != 123)
                return "Employee not found.";

            return "Employee 123 has submitted tax declaration.";
        }

        public async Task<string> AskAsync(string query)
        {
            Console.WriteLine("  Tax Agent executing...");

            var options = new ChatOptions
            {
                Tools = new List<AITool>
            {
                AIFunctionFactory.Create(GetTaxDetails),
                AIFunctionFactory.Create(GetTaxDeclaration)
            }
            };

            var messages = new List<ChatMessage>
        {
            new(ChatRole.System,
                "You are a Tax specialist. Use tax tools to answer questions. Do not invent tax calculations."),

            new(ChatRole.User, query)
        };

            var response = await _client.GetResponseAsync(
                messages, options);

            return response.Text;
        }
    }

}
