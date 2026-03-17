using System.Data;
using Npgsql;

public class Context
{
    private readonly string con =
        @$"Host=localhost;
         Port=5432;
          Username=postgres;
           Database=exam4dotnet;
            Password=12345";

    public IDbConnection GetConnection()
    {
        var connection = new NpgsqlConnection(con);
        connection.Open();
        return connection;
    }
}
