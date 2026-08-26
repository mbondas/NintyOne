using Microsoft.Data.SqlClient;

namespace NinetyOneCSVParse.Repository
{
    public interface IDbConnectionFactory
    {
        SqlConnection CreateConnection();
    }
}
