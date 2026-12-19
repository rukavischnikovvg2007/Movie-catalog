using Npgsql;
using Xunit;

public class DatabaseTests
{
    [Fact]
    public async Task Can_Connect_To_Postgres()
    {
        var connString = Environment.GetEnvironmentVariable("ConnectionStrings__DefaultConnection")
            ?? "Host=localhost;Port=5432;Database=mywebapp_test;Username=postgres;Password=postgres";

        using var conn = new NpgsqlConnection(connString);
        await conn.OpenAsync();
        Assert.Equal(System.Data.ConnectionState.Open, conn.State);
    }
}