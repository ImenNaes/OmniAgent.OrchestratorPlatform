public sealed class RagAnswer
{
    public string Answer { get; init; } = string.Empty;
    public IReadOnlyCollection<SourceReference> Sources { get; init; } = [];
}