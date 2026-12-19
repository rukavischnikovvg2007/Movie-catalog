using Xunit;
using Microsoft.AspNetCore.Mvc.Testing;

public class HomePageTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly WebApplicationFactory<Program> _factory;

    public HomePageTests(WebApplicationFactory<Program> factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task HomePage_ReturnsSuccess()
    {
        var client = _factory.CreateClient();
        var response = await client.GetAsync("/");
        response.EnsureSuccessStatusCode();
    }

    [Fact]
    public async Task LoginPage_ReturnsSuccess()
    {
        var client = _factory.CreateClient();
        var response = await client.GetAsync("/Identity/Account/Login");
        response.EnsureSuccessStatusCode();
    }
}