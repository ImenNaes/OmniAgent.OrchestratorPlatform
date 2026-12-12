using OmniAgent.Orchestrator.HttpClients;
using OmniAgent.Orchestrator.Services.Interfaces;
using OmniAgent.Shared.Contracts;

namespace OmniAgent.Orchestrator.Services.Implementations
{
    public class ChatOrchestrator : IChatOrchestrator
    {
        private readonly IIntentClassifier _classifier;
        private readonly ILlmRouter _llmRouter;
        private readonly IDomainClientFactory _clientFactory;
        public ChatOrchestrator(IIntentClassifier classifier, ILlmRouter llmRouter, IDomainClientFactory clientFactory)
        {
            _classifier = classifier;
            _llmRouter = llmRouter;
            _clientFactory = clientFactory;
        }

        public async Task<ChatResponse> HandleAsync(ChatRequest request, CancellationToken ct = default)
        {
            var domain = await _classifier.DetectDomainAsync(request.Question, ct);
            var model = _llmRouter.SelectModel(domain, request.Question);

            var client = _clientFactory.CreateClient(domain);

            var enriched = request with { Selectedllm = model };

            var response = await client.PostAsJsonAsync("/api/chat/ask", enriched, ct);
            var content = await response.Content.ReadFromJsonAsync<ChatResponse>(cancellationToken: ct);

            return content!;
        }
    }
}
