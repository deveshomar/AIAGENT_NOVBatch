using Microsoft.Extensions.AI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MultiAgent_supervisior.Agents
{
        public class SupervisorAgent
    {
        private readonly IChatClient _client;

        public SupervisorAgent(IChatClient client)
        {
            _client = client;
        }

        public async Task<string> SelectAgentAsync(string query)
        {
            var messages = new List<ChatMessage>
        {
            new(ChatRole.System,
                """
                You are an Employee Management Supervisor.

                Your only responsibility is to select an agent.

                Available agents:

                HR:
                Employee details, department, designation,
                leave balance and HR policies.

                Payroll:
                Salary, salary slips and deductions.

                Tax:
                Tax details and tax declarations.

                Performance:
                Employee performance, ratings and goals.

                Return ONLY valid JSON.

                {
                    "agentName": "HR",
                    "reason": "Employee requested leave details",  
                     
                }

                Valid agentName values:
                HR, Payroll, Tax, Performance.

                Do not call tools.
                Do not answer the user's business question.
                Do not return markdown.
                """),

            new(ChatRole.User, query)
        };

            var response = await _client.GetResponseAsync(messages);

            return response.Text.Trim();
        }
    }

}
