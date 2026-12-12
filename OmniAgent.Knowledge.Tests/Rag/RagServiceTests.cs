using FluentAssertions;
using Microsoft.Extensions.Logging;
using Moq;
using OmniAgent.Knowledge.Application.Abstractions;
using OmniAgent.Knowledge.Application.Models;
using OmniAgent.Knowledge.Infrastructure.Rag;
using Xunit;

public sealed class RagServiceTests
{
    private readonly
        Mock<IRetrievalService>
            _retrievalMock;

    private readonly
        Mock<IPromptBuilder>
            _promptBuilderMock;

    private readonly
        Mock<IChatCompletionService>
            _chatMock;

    private readonly
        Mock<ILogger<RagService>>
            _loggerMock;

    private readonly
        RagService _sut;

    public RagServiceTests()
    {
        _retrievalMock =
            new Mock<IRetrievalService>();

        _promptBuilderMock =
            new Mock<IPromptBuilder>();

        _chatMock =
            new Mock<IChatCompletionService>();

        _loggerMock =
            new Mock<ILogger<RagService>>();

        _sut =
            new RagService(
                _retrievalMock.Object,
                _promptBuilderMock.Object,
                _chatMock.Object,
                _loggerMock.Object);
    }
    [Fact]
    public async Task GenerateAsync_Should_Return_Answer()
    {
        // Arrange

        var question =
            new RagQuestion(
                Guid.NewGuid(),
                "Puis-je reporter mes congés ?");

        var chunks =
            new List<KnowledgeChunk>
            {
            new()
            {
                DocumentId =
                    Guid.NewGuid(),

                FileName =
                    "PolitiqueConges.pdf",

                
                ChunkNumber = 1,

                Content =
                    "Le report est autorisé."
            }
            };

        _retrievalMock
            .Setup(
                x => x.RetrieveAsync(
                    It.IsAny<RagQuestion>(),
                    It.IsAny<CancellationToken>()))
            .ReturnsAsync(chunks);

        _promptBuilderMock
            .Setup(
                x => x.Build(
                    It.IsAny<PromptContext>()))
            .Returns(
                "PROMPT");

        _chatMock
            .Setup(
                x => x.GenerateAsync(
                    "PROMPT",
                    It.IsAny<CancellationToken>()))
            .ReturnsAsync(
                "Réponse Claude");

        // Act

        var result =
            await _sut.GenerateAsync(
                question,
                CancellationToken.None);

        // Assert

        result.Answer.Should()
            .Be(
                "Réponse Claude");

        result.Sources.Should()
            .HaveCount(1);
    }

    [Fact]
    public async Task GenerateAsync_Should_Build_Prompt()
    {
        // Arrange

        _retrievalMock
            .Setup(
                x => x.RetrieveAsync(
                    It.IsAny<RagQuestion>(),
                    It.IsAny<CancellationToken>()))
            .ReturnsAsync(
                Enumerable.Empty<KnowledgeChunk>().ToList());

        _promptBuilderMock
            .Setup(
                x => x.Build(
                    It.IsAny<PromptContext>()))
            .Returns(
                "PROMPT");

        _chatMock
            .Setup(
                x => x.GenerateAsync(
                    It.IsAny<string>(),
                    It.IsAny<CancellationToken>()))
            .ReturnsAsync(
                "Answer");

        // Act

        await _sut.GenerateAsync(
            new RagQuestion(
                Guid.NewGuid(),
                "Question"),
            CancellationToken.None);

        // Assert

        _promptBuilderMock.Verify(
            x =>
                x.Build(
                    It.IsAny<
                        PromptContext>()),
            Times.Once);
    }
    [Fact]
    public async Task GenerateAsync_Should_Call_ChatCompletion()
    {
        // Arrange

        _retrievalMock
            .Setup(
                x => x.RetrieveAsync(
                    It.IsAny<RagQuestion>(),
                    It.IsAny<CancellationToken>()))
            .ReturnsAsync(
                Enumerable.Empty<
                    KnowledgeChunk>().ToList());

        _promptBuilderMock
            .Setup(
                x => x.Build(
                    It.IsAny<PromptContext>()))
            .Returns(
                "PROMPT");

        _chatMock
            .Setup(
                x => x.GenerateAsync(
                    It.IsAny<string>(),
                    It.IsAny<CancellationToken>()))
            .ReturnsAsync(
                "Answer");

        // Act

        await _sut.GenerateAsync(
            new RagQuestion(
                Guid.NewGuid(),
                "Question"),
            CancellationToken.None);

        // Assert

        _chatMock.Verify(
            x =>
                x.GenerateAsync(
                    "PROMPT",
                    It.IsAny<
                        CancellationToken>()),
            Times.Once);
    }

}