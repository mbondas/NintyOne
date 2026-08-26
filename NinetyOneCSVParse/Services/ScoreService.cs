using NinetyOneCSVParse.Models;
using NinetyOneCSVParse.Repository;

namespace NinetyOneCSVParse.Services
{
    public class ScoreService: IScoreService
    {
        private readonly IScoreRepository _scoreRepository;
        private readonly ILogger _logger;
        public ScoreService(IScoreRepository scoreRepository, ILogger<ScoreRepository> logger)
        {
            _logger = logger;
            _scoreRepository = scoreRepository;
        }

        public bool AddScores(string csv) 
        {
            var students = ReadRecords(csv);

            return _scoreRepository.BulkInsertScoresAsync(students).Result;
        }

        public IEnumerable<Score> GetTopScorers() 
        {
            return _scoreRepository.GetTopScorers();
        }

        public Score GetScoreByName(string name)
        {
            return _scoreRepository.GetScoreByName(name);
        }

        private List<Score> ReadRecords(string csv) 
        {
            var students = new List<Score>();
            try
            {
                var rows = csv.Split('\n', StringSplitOptions.RemoveEmptyEntries).Skip(1);
                foreach (var row in rows)
                {
                    var columns = row.Split(",");
                    var student = new Score
                    {
                        Name = columns[0],
                        ScoreValue = int.Parse(columns[1])
                    };
                    students.Add(student);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error reading scores");
                throw;
            }

            return students;
        }
    }
}
