using OmniAgent.Shared.Contracts;

namespace OmniAgent.Gateway.Services
{
    public interface IOrchestratorClient
    {
        Task<ChatResponse> SendAsync(ChatRequest request, CancellationToken ct = default);
    }
}
