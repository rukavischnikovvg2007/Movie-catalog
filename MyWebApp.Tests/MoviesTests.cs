using Microsoft.AspNetCore.Mvc.Testing;
using Xunit;

public class MoviesTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly WebApplicationFactory<Program> _factory;

    public MoviesTests(WebApplicationFactory<Program> factory) => _factory = factory;

    [Fact]
    public async Task MoviesIndex_ReturnsSuccess()
    {
        var client = _factory.CreateClient();
        var response = await client.GetAsync("/Movies");
        response.EnsureSuccessStatusCode();
    }

    [Fact]
    public async Task MoviesSearch_ReturnsSuccess()
    {
        var client = _factory.CreateClient();
        var response = await client.GetAsync("/Movies?Search=test");
        response.EnsureSuccessStatusCode();
    }

    [Fact]
    public async Task MoviesFilterByGenre_ReturnsSuccess()
    {
        var client = _factory.CreateClient();
        var response = await client.GetAsync("/Movies?GenreId=1");
        response.EnsureSuccessStatusCode();
    }

    [Fact]
    public async Task MoviesDetails_NonExistent_ReturnsNotFound()
    {
        var client = _factory.CreateClient();
        var response = await client.GetAsync("/Movies/Details/999999");
        Assert.Equal(System.Net.HttpStatusCode.NotFound, response.StatusCode);
    }
}