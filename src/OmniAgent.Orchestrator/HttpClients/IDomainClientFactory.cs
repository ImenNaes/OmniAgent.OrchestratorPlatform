namespace OmniAgent.Orchestrator.HttpClients
{
    public interface IDomainClientFactory
    {
        HttpClient CreateClient(string domain);
    }
}
