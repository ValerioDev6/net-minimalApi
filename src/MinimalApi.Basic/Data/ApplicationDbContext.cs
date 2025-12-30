using System.Data;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace MinimalApi.Basic.Data;

public class ApplicationDbContext
{
    private readonly IConfiguration _configuration;

    private readonly string _connectionString;

    public ApplicationDbContext(IConfiguration configuration)
    {
        _configuration = configuration;
        _connectionString = _configuration.GetConnectionString("MinimalApiDb")!;
    }

    public IDbConnection CreateConnection => new SqlConnection(_connectionString);
}
