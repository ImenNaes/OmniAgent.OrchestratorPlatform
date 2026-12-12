namespace OmniAgent.Knowledge.Application.Models;
public sealed class PromptContext
{
    public required string Question { get; init; }
    public required string Context { get; set; }    
}