using Azure;
using Azure.Search.Documents;
using Azure.Search.Documents.Models;
using Microsoft.Extensions.Options;
using OmniAgent.Knowledge.Application.Abstractions;
using OmniAgent.Knowledge.Application.Models;
using OmniAgent.Knowledge.Infrastructure.Configurations;

namespace OmniAgent.Knowledge.Infrastructure.Search;
public sealed class AzureSearchRetrievalService: IRetrievalService
{
    private readonly SearchClient _client;
    private readonly IEmbeddingService _embeddingService;
    public AzureSearchRetrievalService(IEmbeddingService embeddingService, IOptions<AzureSearchOptions> options)
    {
        _embeddingService = embeddingService;
        var settings = options.Value;
        _client = new SearchClient(new Uri(settings.Endpoint), settings.IndexName, new AzureKeyCredential(settings.ApiKey));
    }

    public async Task<IReadOnlyCollection<KnowledgeChunk>> RetrieveAsync(RagQuestion question, CancellationToken ct)
    {
        var vector = await _embeddingService.GenerateEmbeddingAsync(question.Question, ct);
        var searchOptions =
            new SearchOptions
            {
                Filter = "",
                    //$"Domain eq '{question.Domain}'",
                Size = 5
            };
        searchOptions
            .VectorSearch
            .Queries
            .Add(new VectorizedQuery(vector)
                {
                    KNearestNeighborsCount = 5,
                    Fields =
                    {
                        "Embedding"
                    }
                });
        var response =
            await _client.SearchAsync<KnowledgeChunk>(
                    searchText: null,
                    searchOptions,
                    ct);
        var chunks = new List<KnowledgeChunk>();
        await foreach (var result in response.Value.GetResultsAsync())
        {
            chunks.Add(
                new KnowledgeChunk
                {
                    DocumentId = result.Document.DocumentId,
                    FileName = result.Document.FileName,
                    Content = result.Document.Content,
                    ChunkNumber = result.Document.ChunkNumber
                });
        }
        return chunks;
    }
}