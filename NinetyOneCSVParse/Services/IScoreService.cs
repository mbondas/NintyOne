using NinetyOneCSVParse.Models;

namespace NinetyOneCSVParse.Services
{
    public interface IScoreService
    {
        public bool AddScores(string csv);
        public IEnumerable<Score> GetTopScorers();
        public Score GetScoreByName(string name);
    }
}
