using AuthAPI.Models;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace AuthAPI.Helpers
{
	public static class JwtHelpers
	{
		public static string GenerateJwtToken(ApplicationUser user, IConfiguration config, IList<string>? roles = null)
		{
			var key = config["Jwt:Key"] ?? throw new ArgumentNullException("Jwt:Key");
			var creds = new SigningCredentials(new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key)), SecurityAlgorithms.HmacSha256);


			var claims = new List<Claim>
{
new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
new Claim(JwtRegisteredClaimNames.Email, user.Email ?? ""),
new Claim("given_name", user.FirstName ?? ""),
new Claim("family_name", user.LastName ?? "")
};


			if (roles != null)
			{
				foreach (var r in roles)
					claims.Add(new Claim(ClaimTypes.Role, r));
			}


			var token = new JwtSecurityToken(
			claims: claims,
			expires: DateTime.UtcNow.AddHours(8),
			signingCredentials: creds
			);


			return new JwtSecurityTokenHandler().WriteToken(token);
		}
	}
}
