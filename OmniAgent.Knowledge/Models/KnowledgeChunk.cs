namespace OmniAgent.Knowledge.Application.Models;

public sealed class KnowledgeChunk
{
    private const int MaxFileNameLength = 260;
    public Guid DocumentId { get; init; }
    public required string FileName { get; init; }
    public int ChunkNumber { get; init; }
    public string? Content  { get; set; }
    public float[]? Embedding { get; set; }
    public double? Score { get; set; }
    public void Validate()
    {
        if (DocumentId == Guid.Empty)
        {
            throw new InvalidOperationException(
                $"{nameof(DocumentId)} cannot be empty.");
        }

        if (string.IsNullOrWhiteSpace(FileName))
        {
            throw new InvalidOperationException(
                $"{nameof(FileName)} is required.");
        }

        if (FileName.Length > MaxFileNameLength)
        {
            throw new InvalidOperationException(
                $"{nameof(FileName)} exceeds {MaxFileNameLength} characters.");
        }

        if (ChunkNumber <= 0)
        {
            throw new InvalidOperationException(
                $"{nameof(ChunkNumber)} must be greater than zero.");
        }

        if (string.IsNullOrWhiteSpace(Content))
        {
            throw new InvalidOperationException(
                $"{nameof(Content)} is required.");
        }

        if (Embedding is { Length: 0 })
        {
            throw new InvalidOperationException(
                $"{nameof(Embedding)} cannot be empty.");
        }

        if (Score is < 0)
        {
            throw new InvalidOperationException(
                $"{nameof(Score)} cannot be negative.");
        }
    }
}