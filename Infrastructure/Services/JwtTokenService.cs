using Aplication.DTOs.User_Management;
using Aplication.Services;
using Domain.Entities.ActionResponse;
using Domain.Entities.UserData;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace Infrastructure.Services;

public class JwtTokenService : ITokenService
{
    private readonly IConfiguration _configuration;

    public JwtTokenService(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    public Task<ActionResponse<string>> GenerateTokenAsync(User user, IEnumerable<Claim> claims)
    {
        var jwtSettings = _configuration.GetSection("Jwt");
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings["Key"]!));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var tokenClaims = new List<Claim>
        {
            new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
            new Claim(JwtRegisteredClaimNames.UniqueName, user.UserName ?? ""),
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim(ClaimTypes.Name, user.Person.FirstNames  ?? ""),
            new Claim(ClaimTypes.Email, user.Email ?? "" ),
            new Claim("PersonId", user.PersonId.ToString()),
            new Claim("FullName", user.Person.FullName),
            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
        };
        tokenClaims.AddRange(claims);

        var expiration = DateTime.UtcNow.AddYears(100);

        var token = new JwtSecurityToken(
            issuer: jwtSettings["Issuer"],
            audience: jwtSettings["Audience"],
            claims: tokenClaims,
            expires: expiration,
            signingCredentials: creds
        );

        var tokenString = new JwtSecurityTokenHandler().WriteToken(token);

        return Task.FromResult(new ActionResponse<string>
        {
            WasSuccessful = true,
            Result = tokenString,
            ResultCode = ResultCode.Ok
        });
    }
}
