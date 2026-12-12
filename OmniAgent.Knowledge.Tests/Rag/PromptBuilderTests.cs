using FluentAssertions;
using OmniAgent.Knowledge.Application.Models;
using OmniAgent.Knowledge.Infrastructure.Rag;
using Xunit;

namespace OmniAgent.Knowledge.Tests.Rag
{
    public class PromptBuilderTests
    {
        [Fact]
        public void Build_Should_Contain_Question_And_Context()
        {
            // Arrange
            var builder = new PromptBuilder();
            var context = new PromptContext
                {
                    Question =
                        "Puis-je reporter mes congés ?",
                    Context =
                        "Le report est autorisé."
                };

            // Act
            var prompt = builder.Build(context);

            // Assert
            prompt.Should().Contain(context.Question);
            prompt.Should().Contain(context.Context);
        }

    }
}
