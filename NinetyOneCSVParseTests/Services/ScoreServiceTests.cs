using FluentAssertions;
using Microsoft.Extensions.Logging;
using Moq;
using NinetyOneCSVParse.Models;
using NinetyOneCSVParse.Repository;
using NinetyOneCSVParse.Services;

namespace NinetyOneCSVParseTests.Services
{
    public class ScoreServiceTests
    {
        private readonly Mock<IScoreRepository> _scoreRepositoryMock;
        private readonly Mock<ILogger<ScoreRepository>> _loggerMock;
        private readonly ScoreService _service;

        public ScoreServiceTests()
        {
            _scoreRepositoryMock = new Mock<IScoreRepository>();
            _loggerMock = new Mock<ILogger<ScoreRepository>>();

            _service = new ScoreService(
                _scoreRepositoryMock.Object,
                _loggerMock.Object);
        }

        [Fact]
        public void GetScoreByName_WhenScoreExists_ReturnsScore()
        {
            // Arrange
            var expectedScore = new Score
            {
                Name = "John",
                ScoreValue = 100
            };

            _scoreRepositoryMock
                .Setup(x => x.GetScoreByName("John"))
                .Returns(expectedScore);

            // Act
            var result = _service.GetScoreByName("John");

            // Assert
            result.Should().BeEquivalentTo(expectedScore);

            _scoreRepositoryMock.Verify(
                x => x.GetScoreByName("John"),
                Times.Once);
        }

        [Fact]
        public void GetScoreByName_WhenScoreDoesNotExist_ReturnsNull()
        {
            // Arrange
            _scoreRepositoryMock
                .Setup(x => x.GetScoreByName("Unknown"))
                .Returns((Score)null);

            // Act
            var result = _service.GetScoreByName("Unknown");

            // Assert
            result.Should().BeNull();

            _scoreRepositoryMock.Verify(
                x => x.GetScoreByName("Unknown"),
                Times.Once);
        }

        [Fact]
        public void GetTopScorers_ShouldReturnScoresFromRepository()
        {
            // Arrange
            var expectedScores = new List<Score>
            {
                new Score { Name = "John", ScoreValue = 100 },
                new Score { Name = "Jane", ScoreValue = 90 }
            };

            _scoreRepositoryMock
                .Setup(x => x.GetTopScorers())
                .Returns(expectedScores);

            // Act
            var result = _service.GetTopScorers();

            // Assert
            result.Should().BeEquivalentTo(expectedScores);

            _scoreRepositoryMock.Verify(
                x => x.GetTopScorers(),
                Times.Once);
        }

        [Fact]
        public void AddScores_WithValidCsv_ShouldParseAndSaveScores()
        {
            // Arrange
            var csv =
                "Name,Score\n" +
                "John,100\n" +
                "Jane,90";

            _scoreRepositoryMock
                .Setup(x => x.BulkInsertScoresAsync(It.IsAny<IEnumerable<Score>>()))
                .ReturnsAsync(true);

            // Act
            var result = _service.AddScores(csv);

            // Assert
            result.Should().BeTrue();

            _scoreRepositoryMock.Verify(
                x => x.BulkInsertScoresAsync(
                    It.Is<IEnumerable<Score>>(scores =>
                        scores.Count() == 2 &&
                        scores.Any(s => s.Name == "John" && s.ScoreValue == 100) &&
                        scores.Any(s => s.Name == "Jane" && s.ScoreValue == 90))),
                Times.Once);
        }

        [Fact]
        public void AddScores_WhenRepositoryReturnsFalse_ShouldReturnFalse()
        {
            // Arrange
            var csv =
                "Name,Score\n" +
                "John,100";

            _scoreRepositoryMock
                .Setup(x => x.BulkInsertScoresAsync(It.IsAny<IEnumerable<Score>>()))
                .ReturnsAsync(false);

            // Act
            var result = _service.AddScores(csv);

            // Assert
            result.Should().BeFalse();

            _scoreRepositoryMock.Verify(
                x => x.BulkInsertScoresAsync(It.IsAny<IEnumerable<Score>>()),
                Times.Once);
        }

        [Fact]
        public void AddScores_WithInvalidScore_ShouldThrowFormatException()
        {
            // Arrange
            var csv =
                "Name,Score\n" +
                "John,InvalidScore";

            // Act
            Action act = () => _service.AddScores(csv);

            // Assert
            act.Should().Throw<FormatException>();

            _scoreRepositoryMock.Verify(
                x => x.BulkInsertScoresAsync(It.IsAny<IEnumerable<Score>>()),
                Times.Never);
        }
    }
}