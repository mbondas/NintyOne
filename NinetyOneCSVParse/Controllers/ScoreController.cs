using Microsoft.AspNetCore.Mvc;
using NinetyOneCSVParse.Models;
using NinetyOneCSVParse.Services;

namespace NinetyOneCSVParse.Controllers
{
    [ApiController]
    [Route("api/scores")]
    public class ScoreController : ControllerBase
    {
        private readonly ILogger<ScoreController> _logger;
        private readonly IScoreService _scoreService;

        public ScoreController(ILogger<ScoreController> logger, IScoreService scoreService)
        {
            _scoreService = scoreService;
            _logger = logger;
        }

        [HttpGet("{name}")]
        public ActionResult<Score> Get(string name)
        {
            _logger.LogInformation("Getting scores for people");

            var score = _scoreService.GetScoreByName(name);

            if (score == null)
            {
                return NotFound();
            }

            return Ok(score);
        }

        [HttpPost]
        public IActionResult Post([FromBody] ScoreRequest scoreRequest)
        {
            _logger.LogInformation("Received name: {csv}", scoreRequest.Csv);

            _scoreService.AddScores(scoreRequest.Csv);

            return Ok();
        }

        [HttpGet("top")]
        public ActionResult<List<Score>> Get()
        {
            _logger.LogInformation("Getting top scores");
            return Ok(_scoreService.GetTopScorers());
        }
    }
}
