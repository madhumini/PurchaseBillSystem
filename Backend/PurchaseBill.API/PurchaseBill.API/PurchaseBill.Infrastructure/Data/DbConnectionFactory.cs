using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System.Data;

public class DbConnectionFactory
{

    private readonly IConfiguration configuration;


    public DbConnectionFactory(
    IConfiguration configuration)
    {
        this.configuration = configuration;
    }


    public IDbConnection Create()
    {

        return new SqlConnection(
        configuration
        .GetConnectionString("DefaultConnection")
        );

    }

}