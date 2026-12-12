using Azure.Search.Documents;
using Azure.Search.Documents.Models;
using OmniAgent.Orchestrator.Services.Interfaces;

namespace OmniAgent.Orchestrator.Services.Implementations
{
    public class EmbeddingsIntentClassifier : IIntentClassifier
    {
        private readonly EmbeddingService _embeddings;
        private readonly SearchClient _search;
        private float? bestScore;
        public EmbeddingsIntentClassifier(EmbeddingService embeddings, SearchClient search)
        {
            _embeddings = embeddings;
            _search = search;
        }

        public async Task<string> DetectDomainAsync(string message, CancellationToken ct = default)
        {
            // 1. Embedding du message
            var vector = await _embeddings.CreateEmbeddingAsync(message, ct);

            //// 2. Client Azure Search
            //var searchClient = new SearchClient(
            //    new Uri(_config["Search:Endpoint"]!),
            //    _config["Search:IndexName"]!),
            //    new AzureKeyCredential(_config["Search:Key"]!)
            //);

            // 3. Nouvelle API vectorielle
            var query = new VectorizedQuery(vector)
            {
                KNearestNeighborsCount = 3,
                Fields = { "embedding" }
            };

            var options = new SearchOptions
            {
                Size = 3,
                VectorSearch = new VectorSearchOptions
                {
                    Queries = { query }
                }
            };

            var results = await _search.SearchAsync<SearchDocument>(
                null,
                options,
                ct
            );
            // 4. Retour du domaine le plus proche
            var first = results.Value.GetResults().FirstOrDefault();

            // Récupérer la chaîne si disponible, sinon essayer TryGetValue, sinon "Unknown"
            var domain = first?.Document?.GetString("domain");
            if (!string.IsNullOrEmpty(domain))
                return domain;

            if (first?.Document != null && first.Document.TryGetValue("domain", out object obj))
                return obj?.ToString() ?? "RH";

            return "RH";
        }
    }
}
