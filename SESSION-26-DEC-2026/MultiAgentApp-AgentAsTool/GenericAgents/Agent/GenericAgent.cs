using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Extensions.AI;
namespace GenericAgents.Agent
{


    public class GenericAgent
    {
        private readonly IChatClient _client;
        private readonly string _agentName;
        private readonly string _instructions;
        private readonly IEnumerable<AITool> _tools;

        public GenericAgent(
            IChatClient client,
            string agentName,
            string instructions,
            IEnumerable<AITool> tools)
        {
            _client = client;
            _agentName = agentName;
            _instructions = instructions;
            _tools = tools;
        }

        public async Task<string> AskLLMAsync(string query)
        {
            Console.WriteLine($"\n[{_agentName}] Processing query...");

            var messages = new List<ChatMessage>
        {
            new(ChatRole.System, _instructions),
            new(ChatRole.User, query)
        };

            var options = new ChatOptions
            {
                Tools = (IList<AITool>)_tools
            };

            var response = await _client.GetResponseAsync(
                messages,
                options);

            Console.WriteLine($"[{_agentName}] Completed.");

            return response.Text;
        }
    }
}
