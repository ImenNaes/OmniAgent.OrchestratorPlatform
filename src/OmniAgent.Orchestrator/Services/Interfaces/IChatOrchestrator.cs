using OmniAgent.Shared.Contracts;

namespace OmniAgent.Orchestrator.Services.Interfaces
{
    public interface IChatOrchestrator
    {
        Task<ChatResponse> HandleAsync(ChatRequest request, CancellationToken ct = default);
    }
}
