using System.Net;
using System.Security.Cryptography;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Protocols.OpenIdConnect;
using Microsoft.IdentityModel.Tokens;
using RiskManagement.Presentation.Api;

internal sealed class AuthenticationChecks(Guid actor, Guid position)
{
    private const string Authority = "https://issuer.example.invalid";
    private readonly SymmetricSecurityKey key = new(RandomNumberGenerator.GetBytes(32));

    public void Register(WebApplicationBuilder host)
    {
        host.Configuration["IdentityAuthorities:0"] = Authority;
        host.Configuration["Auth:Scope"] = "RiskApi";
        host.Configuration["Auth:Audience"] = "";
        host.Services.AddRiskAuthentication(host.Configuration);
        // Use the real bearer handler with local test metadata, never an external discovery request.
        host.Services.Configure<JwtBearerOptions>("Bearer", options =>
        {
            options.Configuration = new OpenIdConnectConfiguration { Issuer = Authority };
            options.Configuration.SigningKeys.Add(key);
        });
    }

    private string Token(string scope, string issuer = Authority, int lifetime = 10, bool validSignature = true)
    {
        var now = DateTime.UtcNow;
        var signingKey = validSignature ? key : new SymmetricSecurityKey(RandomNumberGenerator.GetBytes(32));
        return new JsonWebTokenHandler().CreateToken(new SecurityTokenDescriptor
        {
            Issuer = issuer,
            IssuedAt = now.AddMinutes(-30),
            NotBefore = now.AddMinutes(-30),
            Expires = now.AddMinutes(lifetime),
            SigningCredentials = new SigningCredentials(signingKey, SecurityAlgorithms.HmacSha256),
            Claims = new Dictionary<string, object>
            {
                ["id"] = actor.ToString(), ["activatedPosition"] = position.ToString(), ["scope"] = scope
            }
        });
    }

    public async Task VerifyAsync(HttpClient client)
    {
        const string path = "/api/RiskAccess/Positions";
        async Task Expect(string? token, HttpStatusCode expected)
        {
            client.DefaultRequestHeaders.Authorization = token == null ? null : new("Bearer", token);
            using var response = await client.GetAsync(path);
            if (response.StatusCode != expected)
                throw new Exception($"Position authentication expected {expected}, received {response.StatusCode}");
        }

        await Expect(null, HttpStatusCode.Unauthorized);
        await Expect(Token("RiskApi", validSignature: false), HttpStatusCode.Unauthorized);
        await Expect(Token("RiskApi", "https://other.example.invalid"), HttpStatusCode.Unauthorized);
        await Expect(Token("RiskApi", lifetime: -5), HttpStatusCode.Unauthorized);
        await Expect(Token("UserManagementApi"), HttpStatusCode.Forbidden);
        await Expect(Token("UserManagementApi RiskApi"), HttpStatusCode.OK);
        Console.WriteLine("Signed bearer and position endpoint checks passed");
    }
}
