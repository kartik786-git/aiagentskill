


using Azure.AI.OpenAI;
using Azure.Identity;
using Microsoft.Agents.AI;
using OpenAI;
using OpenAI.Responses;
using System.ClientModel;

//Environment.GetEnvironmentVariable("AZURE_OPENAI_ENDPOINT_URL")
string endpoint = "http://localhost:11434/v1/"
    ?? throw new InvalidOperationException("AZURE_OPENAI_ENDPOINT is not set.");
string deploymentName = Environment.GetEnvironmentVariable("AZURE_OPENAI_DEPLOYMENT_NAME") ?? "llama3.2";


#pragma warning disable MAAI001
var skillsProvider = new FileAgentSkillsProvider(skillPath: Path.Combine(AppContext.BaseDirectory, "skills"));

#pragma warning restore MAAI001

//AzureOpenAIClient azureOpenAIClient = new AzureOpenAIClient(new Uri(endpoint), new DefaultAzureCredential());

OpenAIClient client = new OpenAIClient(new ApiKeyCredential("ollama"), new OpenAIClientOptions { Endpoint = new Uri(endpoint) });
#pragma warning disable OPENAI001
AIAgent agent = client
    .GetResponsesClient(deploymentName)
    .AsAIAgent(new ChatClientAgentOptions
    {
        Name = "SkillsAgent",
        ChatOptions = new()
        {
            Instructions = "You are a helpful assistant.",
        },
        AIContextProviders = [skillsProvider],
    });
#pragma warning restore OPENAI001

//Console.WriteLine("Example 1: Checking expense policy FAQ");
//Console.WriteLine("---------------------------------------");
//AgentResponse response1 = await agent.RunAsync("Are tips reimbursable? I left a 25% tip on a taxi ride and want to know if that's covered.");
//Console.WriteLine($"Agent: {response1.Text}\n");

Console.WriteLine("Example 2: Filing an expense report");
Console.WriteLine("---------------------------------------");
AgentSession session = await agent.CreateSessionAsync();
AgentResponse response2 = await agent.RunAsync("I had 3 client dinners and a $1,200 flight last week. Return a draft expense report and ask about any missing details.",
    session);
Console.WriteLine($"Agent: {response2.Text}\n");