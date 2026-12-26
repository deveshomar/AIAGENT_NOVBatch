using Microsoft.Extensions.AI;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MultiAgentApp.Agents
{

    public class SupervisorAgent
    {
        private readonly IChatClient _client;

        private readonly HRAgent _hr;
        private readonly PayrollAgent _payroll;
        private readonly TaxAgent _tax;
        private readonly PerformanceAgent _performance;

        public SupervisorAgent(
            IChatClient client,
            HRAgent hr,
            PayrollAgent payroll,
            TaxAgent tax,
            PerformanceAgent performance)
        {
            _client = client;
            _hr = hr;
            _payroll = payroll;
            _tax = tax;
            _performance = performance;
        }

        [Description("Delegate employee queries to the HR specialist.")]
        public Task<string> CallHRAgent([Description("HR related user query")] string query)
        {
            Console.WriteLine("\n>>> Supervisor selected HR Agent");
            return _hr.AskAsync(query);
        }

        [Description("Delegate salary and payslip queries to Payroll specialist.")]
        public Task<string> CallPayrollAgent(
            [Description("Payroll related user query")] string query)
        {
            Console.WriteLine("\n>>> Supervisor selected Payroll Agent");
            return _payroll.AskAsync(query);
        }

        [Description("Delegate tax queries to Tax specialist.")]
        public Task<string> CallTaxAgent(
            [Description("Tax related user query")] string query)
        {
            Console.WriteLine("\n>>> Supervisor selected Tax Agent");
            return _tax.AskAsync(query);
        }

        [Description("Delegate performance queries to Performance specialist.")]
        public Task<string> CallPerformanceAgent([Description("Performance related user query")] string query)
        {
            Console.WriteLine("\n>>> Supervisor selected Performance Agent");
            return _performance.AskAsync(query);
        }

        public async Task<string> AskAsync(string query)
        {
            var tools = new List<AITool>
        {
            AIFunctionFactory.Create(CallHRAgent),
            AIFunctionFactory.Create(CallPayrollAgent),
            AIFunctionFactory.Create(CallTaxAgent),
            AIFunctionFactory.Create(CallPerformanceAgent)
        };

            var options = new ChatOptions
            {
                Tools = tools
            };

            var messages = new List<ChatMessage>
        {
            new(ChatRole.System,
                """
                You are an Employee Management Supervisor.

                You have four specialist agents.

                HR Agent:
                Employee information, department, leave and HR policies.

                Payroll Agent:
                Salary, payslip and salary deductions.

                Tax Agent:
                Tax information and tax declarations.

                Performance Agent:
                Employee ratings, goals and feedback.

                Rules:
                1. Delegate questions to the appropriate specialist.
                2. Use multiple specialists if required.
                3. Combine results for questions involving multiple departments.
                4. Never invent employee information.
                5. Do not answer specialist questions without using their agents.
                """),

            new(ChatRole.User, query)
        };

            var response = await _client.GetResponseAsync(
                messages,
                options
            );

            return response.Text;
        }
    }
}
