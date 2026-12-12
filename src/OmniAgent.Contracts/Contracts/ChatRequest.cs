namespace OmniAgent.Shared.Contracts
{
    public record ChatRequest(Guid UserId, string Question, string? Selectedllm);
}
