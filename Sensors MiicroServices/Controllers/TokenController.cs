using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

[ApiController]
[Route("internal/token")]
public class TokenController : ControllerBase
{
    private readonly IConfiguration _config;

    public TokenController(IConfiguration config)
    {
        _config = config;
    }

    [HttpPost]
    public IActionResult IssueToken([FromBody] ServiceAuthRequest request)
    {
        // VERY SIMPLE validation (replace with DB / Vault later)
        if (request.ClientId != "api-gateway" || request.ClientSecret != "secret")
            return Unauthorized();

        var claims = new[]
        {
            new Claim(JwtRegisteredClaimNames.Sub, "api-gateway"),
            new Claim("typ", "service"),
            new Claim("scope", "sensor.ingest")
        };

        var key = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes("THIS_IS_A_VERY_LONG_AND_SECURE_SECRET_KEY_123456!and_again_it_is_very_big_secret_key"));

        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: _config["Jwt:Issuer"],
            audience: _config["Jwt:Audience"],
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(30),
            signingCredentials: creds
        );

        return Ok(new
        {
            access_token = new JwtSecurityTokenHandler().WriteToken(token),
            expires_in = 3000
        });
    }
}

public record ServiceAuthRequest(string ClientId, string ClientSecret);
