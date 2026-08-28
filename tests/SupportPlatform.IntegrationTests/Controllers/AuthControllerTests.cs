using System.Net;
using System.Net.Http.Json;

using SupportPlatform.Application.Dtos;
using Xunit;

namespace SupportPlatform.IntegrationTests.Controllers;

public class AuthControllerTests : IClassFixture<CustomWebApplicationFactory>
{
    private readonly HttpClient _client;

    public AuthControllerTests(CustomWebApplicationFactory factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task RegisterAndLogin_Flow_ShouldReturnValidJwtToken()
    {
        // 1. Register User & Company
        var registerReq = new RegisterRequest(
            CompanyName: "Acme Corp",
            CompanyEmailDomain: "acme.com",
            Email: "admin@acme.com",
            Password: "SecurePassword123!",
            FirstName: "Alice",
            LastName: "Smith"
        );

        var regResponse = await _client.PostAsJsonAsync("/api/auth/register", registerReq);
        Assert.Equal(HttpStatusCode.OK, regResponse.StatusCode);

        var regData = await regResponse.Content.ReadFromJsonAsync<AuthResponse>();
        Assert.NotNull(regData);
        Assert.NotNull(regData.AccessToken);
        Assert.Equal("admin@acme.com", regData.Email);

        // 2. Login User
        var loginReq = new LoginRequest("admin@acme.com", "SecurePassword123!");
        var loginResponse = await _client.PostAsJsonAsync("/api/auth/login", loginReq);
        Assert.Equal(HttpStatusCode.OK, loginResponse.StatusCode);

        var loginData = await loginResponse.Content.ReadFromJsonAsync<AuthResponse>();
        Assert.NotNull(loginData);
        Assert.NotNull(loginData.AccessToken);
    }
}
