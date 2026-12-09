using Microsoft.Copilot;
using Microsoft.Copilot.Rpc;

await using var client = new CopilotClient(new CopilotClientOptions
{
    Mode = CopilotClientMode.CodingAgent,
    GitHub = new ClientGitHubOptions
    {
        UseLoggedInUser = true
    }
});

Console.WriteLine("Connecting to Copilot using your signed-in account...");
await client.StartAsync();

try
{
    var models = await client.ListModelsAsync();
    var model = models.FirstOrDefault();

    if (model is null)
    {
        Console.Error.WriteLine("No models are available. Check your Copilot sign-in and account access.");
        return 1;
    }

    await using var session = await client.CreateSessionAsync(new CreateSessionOptions
    {
        Model = model.Id,
        EnableConfigDiscovery = false,
        Hooks = new()
        {
            EnableRepositoryHooks = false
        },
        Git = new()
        {
            EnableHostGitOperations = false
        },
        Skills = new()
        {
            Enabled = false
        },
        Tools = new SessionToolOptions
        {
            AvailableTools = []
        },
        Permissions = new SessionPermissionOptions
        {
#pragma warning disable MCPSDK001 // Explicit permission decisions are experimental in SDK 2.0.10.
            OnRequest = (_, _) => Task.FromResult(PermissionDecision.Reject("This chat session does not allow tools."))
#pragma warning restore MCPSDK001
        }
    });

    const string prompt = "Explain what a C# interface is in two sentences.";
    Console.WriteLine($"Model: {model.Id}");
    Console.WriteLine($"You: {prompt}");

    var response = await session.SendAndWaitAsync(new MessageOptions { Prompt = prompt });

    if (response is null || string.IsNullOrWhiteSpace(response.Data.Content))
    {
        Console.Error.WriteLine("Copilot did not return a text response.");
        return 1;
    }

    Console.WriteLine($"Agent: {response.Data.Content}");
    return 0;
}
catch (RemoteRpcException exception)
{
    Console.Error.WriteLine($"Copilot request failed: {exception.Message}");
    Console.Error.WriteLine("Check your Copilot CLI sign-in and model access, then try again.");
    return 1;
}
