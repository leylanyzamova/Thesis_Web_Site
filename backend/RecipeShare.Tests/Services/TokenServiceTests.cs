using FluentAssertions;
using Microsoft.Extensions.Configuration;
using RecipeShare.API.Models;
using RecipeShare.API.Services;

namespace RecipeShare.Tests.Services;

public class TokenServiceTests
{
    private TokenService CreateService()
    {
        var config = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["Jwt:Key"] = "TestSecretKey-At-Least-32-Characters-Long!!",
                ["Jwt:Issuer"] = "TestIssuer",
                ["Jwt:Audience"] = "TestAudience"
            })
            .Build();

        return new TokenService(config);
    }

    [Fact]
    public void GenerateToken_ReturnsValidJwtString()
    {
        var service = CreateService();
        var user = new User { Id = 1, Username = "testuser", Email = "test@test.com" };

        var token = service.GenerateToken(user);

        token.Should().NotBeNullOrEmpty();
        token.Split('.').Should().HaveCount(3); // JWT has 3 parts
    }

    [Fact]
    public void GenerateToken_ContainsCorrectUserId()
    {
        var service = CreateService();
        var user = new User { Id = 42, Username = "john", Email = "john@test.com" };

        var token = service.GenerateToken(user);
        var userId = service.GetUserIdFromToken(token);

        userId.Should().Be(42);
    }

    [Fact]
    public void GetUserIdFromToken_InvalidToken_ReturnsNull()
    {
        var service = CreateService();

        var result = service.GetUserIdFromToken("invalid.token.here");

        result.Should().BeNull();
    }

    [Fact]
    public void GetUserIdFromToken_EmptyString_ReturnsNull()
    {
        var service = CreateService();

        var result = service.GetUserIdFromToken("");

        result.Should().BeNull();
    }

    [Fact]
    public void GenerateToken_DifferentUsers_ProduceDifferentTokens()
    {
        var service = CreateService();
        var user1 = new User { Id = 1, Username = "user1", Email = "u1@test.com" };
        var user2 = new User { Id = 2, Username = "user2", Email = "u2@test.com" };

        var token1 = service.GenerateToken(user1);
        var token2 = service.GenerateToken(user2);

        token1.Should().NotBe(token2);
    }
}
