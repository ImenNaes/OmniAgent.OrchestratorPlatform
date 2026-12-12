using Microsoft.Extensions.Logging;
using OmniAgent.Knowledge.Application.Abstractions;
using OmniAgent.Knowledge.Application.Models;

namespace OmniAgent.Knowledge.Infrastructure.Rag
{
    public class KnowledgeIngestionService : IKnowledgeIngestionService
    {
        IBlobStorageService _blobStorage;
        IDocumentExtractionService _documentExtraction;
        IChunkingService _chunking;
        IEmbeddingService _embedding;
        ISearchIndexService _searchIndex;
        ILogger<KnowledgeIngestionService> _logger;
        public KnowledgeIngestionService(IBlobStorageService blobStorage,
          IDocumentExtractionService documentExtraction,
          IChunkingService chunking,
          IEmbeddingService embedding,
          ISearchIndexService searchIndex,
          ILogger<KnowledgeIngestionService> logger)
        {
            _blobStorage = blobStorage;
            _documentExtraction = documentExtraction;
            _chunking = chunking;
            _embedding = embedding;
            _searchIndex = searchIndex;
            _logger = logger;
        }
        public async Task IndexDocumentAsync(KnowledgeDocument document, CancellationToken ct)
        {
            _logger.LogInformation("Starting ingestion for {File}", document.FileName);
            await using var stream = await _blobStorage.DownloadAsync(document.BlobPath, ct);
            var content = await _documentExtraction.ExtractAsync(stream, ct);
            var chunks = _chunking.Split(document, content);
            _logger.LogInformation("{ChunksCount} chunks created", chunks.Count);

            foreach (var chunk in chunks)
            {
                chunk.Embedding = await _embedding.GenerateEmbeddingAsync(chunk.Content!, ct);
            }
            await _searchIndex.IndexAsync(chunks, ct);
            _logger.LogInformation("Indexed {Count} chunks", chunks.Count);
        }
    }
}
