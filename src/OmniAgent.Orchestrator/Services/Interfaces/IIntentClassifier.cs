namespace OmniAgent.Orchestrator.Services.Interfaces
{
    public interface IIntentClassifier
    {
        Task<string> DetectDomainAsync(string message, CancellationToken ct = default);
    }
}
