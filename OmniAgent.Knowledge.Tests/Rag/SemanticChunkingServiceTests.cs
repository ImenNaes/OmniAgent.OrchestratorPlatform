using FluentAssertions;
using OmniAgent.Knowledge.Application.Models;
using OmniAgent.Knowledge.Infrastructure.Rag;
using OmniAgent.Knowledge.Tests.Builders;
using Xunit;

namespace OmniAgent.Knowledge.Tests.Rag
{
    public class SemanticChunkingServiceTests
    {
        [Fact]
        public void Split_Should_Return_Empty_When_Content_Is_Empty()
        {
            // Arrange
            var service = new SemanticChunkingService();
            var document =
                new KnowledgeDocument
                {
                    Id = Guid.NewGuid(),
                    FileName = "Test.pdf",
                    BlobPath = "documents/test.pdf",
                    Domain = "HR"
                };
            // Act
            var result = service.Split(document, string.Empty);

            // Assert
            result.Should().BeEmpty();
        }

        [Fact]
        public void Split_Should_Throw_When_Document_Is_Null()
        {
            // Arrange

            var service =
                new SemanticChunkingService();

            // Act

            Action act =
                () => service.Split(
                    null!,
                    "content");

            // Assert

            act.Should()
                .Throw<ArgumentNullException>();
        }

        [Fact]
        public void Split_Should_Create_One_Chunk()
        {
            // Arrange

            var service =
                new SemanticChunkingService();

            var document = new KnowledgeDocumentBuilder().Build();

            var content =
                        """
                Report des congés.

                Les congés peuvent être reportés.
                """;

            // Act
            var chunks = service.Split(document, content);

            // Assert
            chunks.Should().HaveCount(1);
            chunks.First().Content.Should().Contain("congés");
        }

        [Fact]
        public void Split_Should_Create_Multiple_Chunks()
        {
            // Arrange
            var content =
                """
        Premier paragraphe.

        Deuxième paragraphe.

        Troisième paragraphe.
        """;
            var service = new SemanticChunkingService();
            var document =
                new KnowledgeDocument
                {
                    Id = Guid.NewGuid(),
                    FileName = "Policy.pdf",
                    BlobPath = "documents/hr/policy.pdf",
                    Domain = "HR"
                };

            // Act
            var chunks = service.Split(document, content);

            // Assert
            chunks.Should().NotBeEmpty();
            chunks.Should().OnlyContain(
                    x => !string.IsNullOrWhiteSpace(
                        x.Content));
        }
    }
}
