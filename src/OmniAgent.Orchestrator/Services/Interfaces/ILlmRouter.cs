namespace OmniAgent.Orchestrator.Services.Interfaces
{
    public interface ILlmRouter
    {
        string SelectModel(string domain, string message);
    }
}
