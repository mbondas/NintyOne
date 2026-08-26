using Microsoft.Data.SqlClient;
using NinetyOneCSVParse.Models;
using System.Data;

namespace NinetyOneCSVParse.Repository
{
    public class ScoreRepository : IScoreRepository
    {
        private readonly ILogger<ScoreRepository> _logger;
        private readonly string _connectionString;

        public ScoreRepository(IConfiguration configuration, ILogger<ScoreRepository> logger)
        {
            _logger = logger;
            _connectionString = configuration.GetConnectionString("DefaultConnection")
                ?? throw new InvalidOperationException("Connection string not found.");

            EnsureScoresTableExists();
        }

        public void EnsureScoresTableExists()
        {
            const string query = @"
                IF NOT EXISTS (
                    SELECT *
                    FROM sys.tables
                    WHERE name = 'Scores'
                )
                BEGIN
                    CREATE TABLE Scores
                    (
                        Id INT IDENTITY(1,1) PRIMARY KEY,
                        Name NVARCHAR(255) NOT NULL,
                        Score INT NOT NULL
                    );

                    INSERT INTO Scores (Name, Score)
                    VALUES
                        ('Alice', 95),
                        ('Bob', 87),
                        ('Charlie', 78),
                        ('Diana', 92),
                        ('Ethan', 85);
                END";

            try
            {
                using var connection = new SqlConnection(_connectionString);
                connection.Open();

                using var command = new SqlCommand(query, connection);
                command.ExecuteNonQuery();

                _logger.LogInformation("Scores table checked/created successfully.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating Scores table.");
                throw;
            }
        }

        public async Task<bool> BulkInsertScoresAsync(IEnumerable<Score> scores)
        {
            try
            {
                var dataTable = new DataTable();
                dataTable.Columns.Add("Name", typeof(string));
                dataTable.Columns.Add("Score", typeof(int));

                foreach (var score in scores)
                {
                    dataTable.Rows.Add(score.Name, score.ScoreValue);
                }

                await using var connection = new SqlConnection(_connectionString);
                await connection.OpenAsync();

                using var bulkCopy = new SqlBulkCopy(connection)
                {
                    DestinationTableName = "Scores",
                    BatchSize = 1000
                };

                bulkCopy.ColumnMappings.Add("Name", "Name");
                bulkCopy.ColumnMappings.Add("Score", "Score");

                await bulkCopy.WriteToServerAsync(dataTable);

                _logger.LogInformation(
                    "Successfully inserted {Count} score records.",
                    dataTable.Rows.Count);

                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error bulk inserting scores.");
                throw;
            }
        }


        public Score? GetScoreByName(string name)
        {
            const string query = @"
                SELECT Id, Name, Score
                FROM Scores
                WHERE Name = @Name";

            try
            {
                using var connection = new SqlConnection(_connectionString);
                connection.Open();

                using var command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@Name", name);

                using var reader = command.ExecuteReader();

                if (reader.Read())
                {
                    return new Score
                    {
                        Name = reader.GetString(reader.GetOrdinal("Name")),
                        ScoreValue = reader.GetInt32(reader.GetOrdinal("Score"))
                    };
                }

                return null;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving score for {Name}", name);
                throw;
            }
        }

        public IEnumerable<Score> GetTopScorers()
        {
            const string query = @"
                SELECT Name, Score
                FROM Scores
                WHERE Score = (SELECT MAX(Score) FROM Scores)
                ORDER BY Name ASC";

            try
            {
                var topScorers = new List<Score>();

                using var connection = new SqlConnection(_connectionString);
                connection.Open();

                using var command = new SqlCommand(query, connection);
                using var reader = command.ExecuteReader();

                while (reader.Read())
                {
                    topScorers.Add(new Score
                    {
                        Name = reader.GetString(reader.GetOrdinal("Name")),
                        ScoreValue = reader.GetInt32(reader.GetOrdinal("Score"))
                    });
                }

                return topScorers;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving top scorers");
                throw;
            }
        }

    }
}