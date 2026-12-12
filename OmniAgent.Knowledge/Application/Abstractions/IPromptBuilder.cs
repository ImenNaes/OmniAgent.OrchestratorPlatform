using OmniAgent.Knowledge.Application.Models;

namespace OmniAgent.Knowledge.Application.Abstractions;
public interface IPromptBuilder
{
    string Build(PromptContext context);
}