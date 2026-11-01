using System;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using OnGaki_Server.ModelsDB;

namespace OnGaki_Server.Services.AuthServices;

public class JwtService(IOptions<AuthSettings> options)
{
    public string GenerateToken (User user)
    {
        var claims = new List<Claim>
        {
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim("Email", user.Email),
            new Claim("Phone", user.Phone),
            new Claim("Username", user.Username),
            new Claim("Role", user.Role.Name),
            new Claim("CountryCode", user.CountryCode ?? string.Empty),
            new Claim("AvatarPath", user.AvatarPath ?? string.Empty),
            new Claim("Datebirth", user.Datebirth.ToString())
        };

        var jwtToken = new JwtSecurityToken(
            expires: DateTime.UtcNow.Add(TimeSpan.FromDays(14)),
            claims: claims,
            signingCredentials: new Microsoft.IdentityModel.Tokens.SigningCredentials(
                new SymmetricSecurityKey(Encoding.UTF8.GetBytes(options.Value.SecretKey)),
                SecurityAlgorithms.HmacSha256
            )
        );

        return new JwtSecurityTokenHandler().WriteToken(jwtToken);
    }

}
