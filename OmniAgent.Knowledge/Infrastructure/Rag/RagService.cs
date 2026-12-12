using Microsoft.Extensions.Logging;
using OmniAgent.Knowledge.Application.Abstractions;
using OmniAgent.Knowledge.Application.Models;

namespace OmniAgent.Knowledge.Infrastructure.Rag;
public sealed class RagService : IRagService
{
    private readonly IRetrievalService _retrieval;
    private readonly IPromptBuilder _promptBuilder;
    private readonly IChatCompletionService _chat;
    private readonly ILogger _logger;

    public RagService(IRetrievalService retrieval, IPromptBuilder promptBuilder, IChatCompletionService chat, ILogger logger)
    {
        _retrieval = retrieval;
        _promptBuilder = promptBuilder;
        _chat = chat;
        _logger = logger;
    }
    public async Task<RagAnswer> GenerateAsync(
       RagQuestion question,
       CancellationToken ct)
    {
        ArgumentNullException.ThrowIfNull(question);

        _logger.LogInformation(
            "Generating RAG answer");

        var chunks =
            await _retrieval
                .RetrieveAsync(
                    question,
                    ct);

        var context =
            string.Join(
                Environment.NewLine + Environment.NewLine,
                chunks.Select(x => x.Content));

        var promptContext =
            new PromptContext
            {
                Question = question.Question,
                Context = context
            };

        var prompt =
            _promptBuilder.Build(
                promptContext);

        var answer =
             await _chat.GenerateAsync(
                prompt,
                ct);

        var sources =
            chunks
                .Select(x =>
                    new SourceReference
                    {
                        FileName = x.FileName
                    })
                .DistinctBy(x => x.FileName)
                .ToList();

        return new RagAnswer
        {
            Answer = answer,
            Sources = sources
        };
    }
}