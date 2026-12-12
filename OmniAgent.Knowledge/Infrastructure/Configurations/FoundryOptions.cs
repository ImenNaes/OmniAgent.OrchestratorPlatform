namespace OmniAgent.Knowledge.Infrastructure.Configurations;
public sealed class FoundryOptions
{
    public const string SectionName = "Foundry";
    public required string Endpoint { get; init; }
    public required string ApiKey { get; init; }
    public required string EmbeddingDeployment { get; init; }
    public required string ChatDeployment { get; init; }
}