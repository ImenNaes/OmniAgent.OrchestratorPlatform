using Azure.AI.OpenAI;
using OpenAI.Embeddings;

namespace OmniAgent.Orchestrator.Services
{
    public class EmbeddingService
    {
        private readonly AzureOpenAIClient _client;
        private readonly string _deployment;

        public EmbeddingService(AzureOpenAIClient client, IConfiguration config)
        {
            _client = client;
            _deployment = "embeddings-classifier";
            //_deployment = config["OpenAI:EmbeddingsDeployment"]!;
            
        }

        public async Task<float[]> CreateEmbeddingAsync(string text, CancellationToken ct = default)
        {
            var embeddingClient = _client.GetEmbeddingClient(_deployment);

            var response = await embeddingClient.GenerateEmbeddingAsync(
                text,
                new EmbeddingGenerationOptions(),
                ct  
            );
            return response.Value.ToFloats().ToArray();
        }
    }
}
