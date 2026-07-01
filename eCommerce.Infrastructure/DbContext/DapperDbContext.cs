using Microsoft.Extensions.Configuration;
using Npgsql;
using System.Data;

namespace eCommerce.Infrastructure.DbContext;

public class DapperDbContext
{
    private readonly IConfiguration _configuartion;
    private readonly IDbConnection _connection;

    public DapperDbContext(IConfiguration configuartion)
    {
        _configuartion = configuartion;
        string connectionStringTemplate =
            _configuartion.GetConnectionString("PostgresConnection")!;


        string connectionString =
            connectionStringTemplate
            .Replace("$POSTGRES_HOST",
            Environment.GetEnvironmentVariable("POSTGRES_HOST"))
            .Replace("$POSTGRES_PORT",
            Environment.GetEnvironmentVariable("POSTGRES_PORT"))
            .Replace("$POSTGRES_DATABASE",
            Environment.GetEnvironmentVariable("POSTGRES_DATABASE"))
            .Replace("$POSTGRES_USER",
            Environment.GetEnvironmentVariable("POSTGRES_USER"))
            .Replace("$POSTGRES_PASSWORD",
            Environment.GetEnvironmentVariable("POSTGRES_PASSWORD"));



        _connection = new NpgsqlConnection(connectionString);

    }

    public IDbConnection DbConnection => _connection;
}
