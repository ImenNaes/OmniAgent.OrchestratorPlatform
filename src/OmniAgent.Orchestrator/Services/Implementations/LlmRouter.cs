using OmniAgent.Orchestrator.Services.Interfaces;

namespace OmniAgent.Orchestrator.Services.Implementations
{
    public class LlmRouter : ILlmRouter
    {
        public string SelectModel(string domain, string message)
        {
            var isComplex = message.Length > 200 || message.Contains("analyse", StringComparison.OrdinalIgnoreCase);
            return domain switch
            {
                "RH" => isComplex ? "gpt4o-rh" : "gpt4o-mini-rh",
                "Finance" => isComplex ? "gpt4o-finance" : "gpt4o-mini-finance",
                "IT" => isComplex ? "gpt4o-it" : "gpt4o-mini-it",
                _ => "gpt4o-mini"
            };
        }
    }
}