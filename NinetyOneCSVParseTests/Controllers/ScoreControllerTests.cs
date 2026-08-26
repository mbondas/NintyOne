using FluentAssertions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Moq;
using NinetyOneCSVParse.Controllers;
using NinetyOneCSVParse.Models;
using NinetyOneCSVParse.Services;

namespace NinetyOneCSVParseTests.Controllers
{
    public class ScoreControllerTests
    {
        private readonly Mock<ILogger<ScoreController>> _loggerMock;
        private readonly Mock<IScoreService> _scoreServiceMock;
        private readonly ScoreController _controller;

        public ScoreControllerTests()
        {
            _loggerMock = new Mock<ILogger<ScoreController>>();
            _scoreServiceMock = new Mock<IScoreService>();

            _controller = new ScoreController(
                _loggerMock.Object,
                _scoreServiceMock.Object);
        }

        [Fact]
        public void Get_WhenScoreExists_ReturnsOkWithScore()
        {
            // Arrange
            var name = "John";
            var expectedScore = new Score
            {
                Name = name,
                ScoreValue = 100
            };

            _scoreServiceMock
                .Setup(x => x.GetScoreByName(name))
                .Returns(expectedScore);

            // Act
            var result = _controller.Get(name);

            // Assert
            var okResult = result.Result.Should().BeOfType<OkObjectResult>().Subject;
            okResult.Value.Should().BeEquivalentTo(expectedScore);

            _scoreServiceMock.Verify(
                x => x.GetScoreByName(name),
                Times.Once);
        }

        [Fact]
        public void Get_WhenScoreDoesNotExist_ReturnsNotFound()
        {
            // Arrange
            var name = "Unknown";

            _scoreServiceMock
                .Setup(x => x.GetScoreByName(name))
                .Returns((Score)null);

            // Act
            var result = _controller.Get(name);

            // Assert
            result.Result.Should().BeOfType<NotFoundResult>();

            _scoreServiceMock.Verify(
                x => x.GetScoreByName(name),
                Times.Once);
        }

        [Fact]
        public void Post_ShouldCallAddScores_AndReturnOk()
        {
            // Arrange
            var request = new ScoreRequest
            {
                Csv = "John,100"
            };

            // Act
            var result = _controller.Post(request);

            // Assert
            result.Should().BeOfType<OkResult>();

            _scoreServiceMock.Verify(
                x => x.AddScores(request.Csv),
                Times.Once);
        }

        [Fact]
        public void GetTop_ShouldReturnOkWithTopScorers()
        {
            // Arrange
            var scores = new List<Score>
            {
                new Score { Name = "John", ScoreValue = 100 },
                new Score { Name = "Jane", ScoreValue = 90 }
            };

            _scoreServiceMock
                .Setup(x => x.GetTopScorers())
                .Returns(scores);

            // Act
            var result = _controller.Get();

            // Assert
            var okResult = result.Result.Should().BeOfType<OkObjectResult>().Subject;
            okResult.Value.Should().BeEquivalentTo(scores);

            _scoreServiceMock.Verify(
                x => x.GetTopScorers(),
                Times.Once);
        }
    }
}