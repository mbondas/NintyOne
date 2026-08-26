using FluentAssertions;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Moq;
using NinetyOneCSVParse.Models;
using NinetyOneCSVParse.Repository;

namespace NinetyOneCSVParseTests.Repository
{
    public class ScoreRepositoryTests
    {
        private readonly Mock<ILogger<ScoreRepository>> _loggerMock;
        private readonly IConfiguration _configuration;
        private readonly ScoreRepository _repository;

        public ScoreRepositoryTests()
        {
            _loggerMock = new Mock<ILogger<ScoreRepository>>();

            _configuration = new ConfigurationBuilder()
                .AddInMemoryCollection(new Dictionary<string, string?>
                {
                    {
                        "ConnectionStrings:DefaultConnection",
                        "Server=(localdb)\\MSSQLLocalDB;Database=ScoreRepositoryTests;Trusted_Connection=True;"
                    }
                })
                .Build();

            _repository = new ScoreRepository(
                _configuration,
                _loggerMock.Object);
        }

        [Fact]
        public async Task BulkInsertScoresAsync_WhenScoresProvided_ReturnsTrue()
        {
            // Arrange
            var scores = new List<Score>
            {
                new Score
                {
                    Name = "John",
                    ScoreValue = 100
                },
                new Score
                {
                    Name = "Jane",
                    ScoreValue = 90
                }
            };

            // Act
            var result = await _repository.BulkInsertScoresAsync(scores);

            // Assert
            result.Should().BeTrue();
        }

        [Fact]
        public async Task GetScoreByName_WhenScoreExists_ReturnsScore()
        {
            // Arrange
            var score = new Score
            {
                Name = "RepositoryTestUser",
                ScoreValue = 88
            };

            await _repository.BulkInsertScoresAsync(new[] { score });

            // Act
            var result = _repository.GetScoreByName("RepositoryTestUser");

            // Assert
            result.Should().NotBeNull();
            result!.Name.Should().Be("RepositoryTestUser");
            result.ScoreValue.Should().Be(88);
        }

        [Fact]
        public void GetScoreByName_WhenScoreDoesNotExist_ReturnsNull()
        {
            // Act
            var result = _repository.GetScoreByName("UnknownUser");

            // Assert
            result.Should().BeNull();
        }

        [Fact]
        public async Task GetTopScorers_WhenTopScoreExists_ReturnsTopScorers()
        {
            // Arrange
            await _repository.BulkInsertScoresAsync(new[]
            {
                new Score
                {
                    Name = "TopUser1",
                    ScoreValue = 999
                },
                new Score
                {
                    Name = "TopUser2",
                    ScoreValue = 999
                },
                new Score
                {
                    Name = "NormalUser",
                    ScoreValue = 100
                }
            });

            // Act
            var result = _repository.GetTopScorers();

            // Assert
            result.Should().NotBeEmpty();
            result.Should().OnlyContain(x => x.ScoreValue == 999);
            result.Select(x => x.Name)
                  .Should()
                  .Contain(new[]
                  {
                      "TopUser1",
                      "TopUser2"
                  });
        }

        [Fact]
        public void EnsureScoresTableExists_ShouldNotThrow()
        {
            // Act
            var action = () => _repository.EnsureScoresTableExists();

            // Assert
            action.Should().NotThrow();
        }
    }
}