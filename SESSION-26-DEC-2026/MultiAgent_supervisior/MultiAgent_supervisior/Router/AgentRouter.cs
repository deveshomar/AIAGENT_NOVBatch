using MultiAgent_supervisior.Agents;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MultiAgent_supervisior.Router
{

    public class AgentRouter
    {
        private readonly HRAgent _hr;
        private readonly PayrollAgent _payroll;
        private readonly TaxAgent _tax;
        private readonly PerformanceAgent _performance;

        public AgentRouter(
            HRAgent hr,
            PayrollAgent payroll,
            TaxAgent tax,
            PerformanceAgent performance)
        {
            _hr = hr;
            _payroll = payroll;
            _tax = tax;
            _performance = performance;
        }

        public async Task<string> ExecuteAsync(
            string agentName,
            string query)
        {
            switch (agentName.Trim().ToLowerInvariant())
            {
                case "hr":

                    Console.WriteLine("HR Agent Loaded");

                    return await _hr.AskAsync(query);

                case "payroll":

                    Console.WriteLine("Payroll Agent Loaded");

                    return await _payroll.AskAsync(query);

                case "tax":

                    Console.WriteLine("Tax Agent Loaded");

                    return await _tax.AskAsync(query);

                case "performance":

                    Console.WriteLine("Performance Agent Loaded");

                    return await _performance.AskAsync(query);

                default:

                    throw new InvalidOperationException(
                        "Unknown agent: " + agentName);
            }
        }
    }

}
