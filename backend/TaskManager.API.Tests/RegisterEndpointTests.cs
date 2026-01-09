using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc.Testing;
using Xunit;

namespace TaskManager.API.Tests;

public class RegisterEndpointTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly WebApplicationFactory<Program> _factory;

    public RegisterEndpointTests(WebApplicationFactory<Program> factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task Post_Register_ReturnsCreatedAndUserId()
    {
        var client = _factory.CreateClient();
        var payload = new { email = "user@example.com", password = "password123" };
        var res = await client.PostAsJsonAsync("/api/auth/register", payload);
        Assert.Equal(HttpStatusCode.Created, res.StatusCode);
        var content = await res.Content.ReadFromJsonAsync<RegisterResponse>();
        Assert.NotNull(content);
        Assert.False(string.IsNullOrWhiteSpace(content!.userId));
    }

    private record RegisterResponse(string userId);
}
