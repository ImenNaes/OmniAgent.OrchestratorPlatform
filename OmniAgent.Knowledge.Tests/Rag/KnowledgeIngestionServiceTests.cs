using Microsoft.Extensions.Logging;
using Moq;
using OmniAgent.Knowledge.Application.Abstractions;
using OmniAgent.Knowledge.Application.Models;
using OmniAgent.Knowledge.Infrastructure.Rag;
using Xunit;

public sealed class KnowledgeIngestionServiceTests
{
    private readonly
        Mock<IBlobStorageService>
            _blobMock;

    private readonly
        Mock<IDocumentExtractionService>
            _extractionMock;

    private readonly
        Mock<IChunkingService>
            _chunkingMock;

    private readonly
        Mock<IEmbeddingService>
            _embeddingMock;

    private readonly
        Mock<ISearchIndexService>
            _searchMock;

    private readonly
        Mock<ILogger<
            KnowledgeIngestionService>>
            _loggerMock;

    private readonly
        KnowledgeIngestionService
            _sut;

    public KnowledgeIngestionServiceTests()
    {
        _blobMock =
            new Mock<IBlobStorageService>();

        _extractionMock =
            new Mock<IDocumentExtractionService>();

        _chunkingMock =
            new Mock<IChunkingService>();

        _embeddingMock =
            new Mock<IEmbeddingService>();

        _searchMock =
            new Mock<ISearchIndexService>();

        _loggerMock =
            new Mock<
                ILogger<
                    KnowledgeIngestionService>>();

        _sut =
            new KnowledgeIngestionService(
                _blobMock.Object,
                _extractionMock.Object,
                _chunkingMock.Object,
                _embeddingMock.Object,
                _searchMock.Object,
                _loggerMock.Object);
    }

    [Fact]
    public async Task IndexDocumentAsync_Should_Index_Chunks()
    {
        // Arrange

        var document =
            new KnowledgeDocument
            {
                Id = Guid.NewGuid(),

                FileName =
                    "Policy.pdf",

                BlobPath =
                    "documents/hr/policy.pdf",

                Domain = "HR",

                CreatedAtUtc =
                    DateTime.UtcNow
            };

        var stream =
            new MemoryStream();

        var chunks =
            new List<KnowledgeChunk>
            {
            new()
            {
                DocumentId =
                    document.Id,

                FileName =
                    document.FileName,


                ChunkNumber = 1,

                Content =
                    "Policy Content"
            }
            };

        _blobMock
            .Setup(
                x => x.DownloadAsync(
                    It.IsAny<string>(),
                    It.IsAny<CancellationToken>()))
            .ReturnsAsync(stream);

        _extractionMock
            .Setup(
                x => x.ExtractAsync(
                    It.IsAny<Stream>(),
                    It.IsAny<CancellationToken>()))
            .ReturnsAsync(
                "Policy Content");

        _chunkingMock
            .Setup(
                x => x.Split(
                    document,
                    It.IsAny<string>()))
            .Returns(chunks);

        _embeddingMock
            .Setup(
                x => x.GenerateEmbeddingAsync(
                    It.IsAny<string>(),
                    It.IsAny<CancellationToken>()))
            .ReturnsAsync(
                [0.1f, 0.2f]);

        // Act

        await _sut.IndexDocumentAsync(
            document,
            CancellationToken.None);

        // Assert

        _searchMock.Verify(
            x =>
                x.IndexAsync(
                    It.IsAny<
                        IReadOnlyCollection<
                            KnowledgeChunk>>(),
                    It.IsAny<
                        CancellationToken>()),
            Times.Once);
    }

    [Fact]
    public async Task IndexDocumentAsync_Should_Download_Document()
    {
        // Arrange

        var document =
            new KnowledgeDocument
            {
                Id = Guid.NewGuid(),

                FileName = "Policy.pdf",

                BlobPath =
                    "documents/hr/policy.pdf",

                Domain = "HR",

                CreatedAtUtc =
                    DateTime.UtcNow
            };

        var stream =
            new MemoryStream();

        _blobMock
            .Setup(
                x => x.DownloadAsync(
                    It.IsAny<string>(),
                    It.IsAny<CancellationToken>()))
            .ReturnsAsync(stream);

        _extractionMock
            .Setup(
                x => x.ExtractAsync(
                    It.IsAny<Stream>(),
                    It.IsAny<CancellationToken>()))
            .ReturnsAsync(
                "Policy Content");

        _chunkingMock
            .Setup(
                x => x.Split(
                    It.IsAny<KnowledgeDocument>(),
                    It.IsAny<string>()))
            .Returns([]);

        // Act

        await _sut.IndexDocumentAsync(
            document,
            CancellationToken.None);

        // Assert

        _blobMock.Verify(
            x =>
                x.DownloadAsync(
                    document.BlobPath,
                    It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Fact]
    public async Task IndexDocumentAsync_Should_Generate_Embeddings()
    {
        // Arrange

        var document =
            new KnowledgeDocument
            {
                Id = Guid.NewGuid(),

                FileName = "Policy.pdf",

                BlobPath =
                    "documents/hr/policy.pdf",

                Domain = "HR",

                CreatedAtUtc =
                    DateTime.UtcNow
            };

        var stream =
            new MemoryStream();

        var chunks =
            new List<KnowledgeChunk>
            {
            new()
            {
                DocumentId =
                    document.Id,

                FileName =
                    document.FileName,

                ChunkNumber = 1,

                Content =
                    "Policy Content"
            }
            };

        _blobMock
            .Setup(
                x => x.DownloadAsync(
                    It.IsAny<string>(),
                    It.IsAny<CancellationToken>()))
            .ReturnsAsync(stream);

        _extractionMock
            .Setup(
                x => x.ExtractAsync(
                    It.IsAny<Stream>(),
                    It.IsAny<CancellationToken>()))
            .ReturnsAsync(
                "Policy Content");

        _chunkingMock
            .Setup(
                x => x.Split(
                    It.IsAny<KnowledgeDocument>(),
                    It.IsAny<string>()))
            .Returns(chunks);

        _embeddingMock
            .Setup(
                x => x.GenerateEmbeddingAsync(
                    It.IsAny<string>(),
                    It.IsAny<CancellationToken>()))
            .ReturnsAsync(
                [0.1f, 0.2f]);

        // Act

        await _sut.IndexDocumentAsync(
            document,
            CancellationToken.None);

        // Assert

        _embeddingMock.Verify(
            x =>
                x.GenerateEmbeddingAsync(
                    "Policy Content",
                    It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Fact]
    public async Task IndexDocumentAsync_Should_Extract_Document_Content()
    {
        // Arrange

        var document =
            new KnowledgeDocument
            {
                Id = Guid.NewGuid(),

                FileName = "Policy.pdf",

                BlobPath =
                    "documents/hr/policy.pdf",

                Domain = "HR",

                CreatedAtUtc =
                    DateTime.UtcNow
            };

        var stream =
            new MemoryStream();

        _blobMock
            .Setup(
                x => x.DownloadAsync(
                    It.IsAny<string>(),
                    It.IsAny<CancellationToken>()))
            .ReturnsAsync(stream);

        _extractionMock
            .Setup(
                x => x.ExtractAsync(
                    It.IsAny<Stream>(),
                    It.IsAny<CancellationToken>()))
            .ReturnsAsync(
                "Policy Content");

        _chunkingMock
            .Setup(
                x => x.Split(
                    It.IsAny<KnowledgeDocument>(),
                    It.IsAny<string>()))
            .Returns([]);

        // Act

        await _sut.IndexDocumentAsync(
            document,
            CancellationToken.None);

        // Assert

        _extractionMock.Verify(
            x =>
                x.ExtractAsync(
                    It.IsAny<Stream>(),
                    It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Fact]
    public async Task IndexDocumentAsync_Should_Split_Content_Into_Chunks()
    {
        // Arrange

        var document =
            new KnowledgeDocument
            {
                Id = Guid.NewGuid(),

                FileName = "Policy.pdf",

                BlobPath =
                    "documents/hr/policy.pdf",

                Domain = "HR",

                CreatedAtUtc =
                    DateTime.UtcNow
            };

        var stream =
            new MemoryStream();

        const string extractedContent =
            "Le report des congés est autorisé.";

        _blobMock
            .Setup(
                x => x.DownloadAsync(
                    It.IsAny<string>(),
                    It.IsAny<CancellationToken>()))
            .ReturnsAsync(stream);

        _extractionMock
            .Setup(
                x => x.ExtractAsync(
                    It.IsAny<Stream>(),
                    It.IsAny<CancellationToken>()))
            .ReturnsAsync(
                extractedContent);

        _chunkingMock
            .Setup(
                x => x.Split(
                    It.IsAny<KnowledgeDocument>(),
                    It.IsAny<string>()))
            .Returns([]);

        // Act

        await _sut.IndexDocumentAsync(
            document,
            CancellationToken.None);

        // Assert

        _chunkingMock.Verify(
            x =>
                x.Split(
                    document,
                    extractedContent),
            Times.Once);
    }
}