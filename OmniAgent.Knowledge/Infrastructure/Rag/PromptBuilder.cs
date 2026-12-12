using System.Text;
using OmniAgent.Knowledge.Application.Abstractions;
using OmniAgent.Knowledge.Application.Models;

namespace OmniAgent.Knowledge.Infrastructure.Rag;
public sealed class PromptBuilder
    : IPromptBuilder
{
    public string Build(
        PromptContext context)
    {
        var prompt =
            new StringBuilder();

        prompt.AppendLine(
            """
            Tu es un assistant RH.

            Utilise uniquement les informations
            présentes dans le contexte fourni.

            Si le contexte ne contient pas la réponse,
            indique clairement que l'information n'est
            pas disponible.

            N'invente jamais une réponse.

            Réponds en français.
            """);

        prompt.AppendLine();

        prompt.AppendLine("CONTEXTE");

        prompt.AppendLine(
            context.Context);

        prompt.AppendLine();

        prompt.AppendLine("QUESTION");

        prompt.AppendLine(
            context.Question);

        return prompt.ToString();
    }
}