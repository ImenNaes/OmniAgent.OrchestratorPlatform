namespace OmniAgent.Shared.Contracts
{
    public record ChatResponse(string Answer, string Domain, IReadOnlyList<string>? Sources);
}
