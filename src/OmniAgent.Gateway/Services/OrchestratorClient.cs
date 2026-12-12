using OmniAgent.Shared.Contracts;

namespace OmniAgent.Gateway.Services
{
    public class OrchestratorClient : IOrchestratorClient
    {
        private readonly HttpClient _http;

        public OrchestratorClient(HttpClient http)
        {
            _http = http;
        }
        public async Task<ChatResponse> SendAsync(ChatRequest request, CancellationToken ct = default)
        {
            var response = await _http.PostAsJsonAsync("/api/chat/ask", request, ct);

            response.EnsureSuccessStatusCode();

            var content = await response.Content.ReadFromJsonAsync<ChatResponse>(cancellationToken: ct);

            return content!;
        }
    }
}
