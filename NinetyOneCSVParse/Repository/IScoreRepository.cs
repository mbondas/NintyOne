using NinetyOneCSVParse.Models;

namespace NinetyOneCSVParse.Repository
{
    public interface IScoreRepository
    {
        public Score? GetScoreByName(string name);
        public Task<bool> BulkInsertScoresAsync(IEnumerable<Score> scores);
        public IEnumerable<Score> GetTopScorers();
    }
}
