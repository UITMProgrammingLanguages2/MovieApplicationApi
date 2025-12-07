using System.IdentityModel.Tokens.Jwt;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.Tokens;
using JwtRegisteredClaimNames = Microsoft.IdentityModel.JsonWebTokens.JwtRegisteredClaimNames;

namespace MovieApplicationApi.Controllers
{
    [Route("[controller]")]
    [ApiController]
    [AllowAnonymous]
    public class AuthenticationController : ControllerBase
    {
        private const string JwtSecretKey = "*wYZp!_(Z%Je=Y:,Ij(bNmwsmT?eWFCmx*OG9,1H;=]0s99N8Kyz8RS4~w[_<$3!2025";
        private const string JwtIssuer = "MovieApplicationApi";
        private const string JwtAudience = "MovieApplicationApiClients";

        [HttpPost]
        public IActionResult Login([FromBody] LoginData loginData)
        {
            var user = ApplicationUser.Users.FirstOrDefault(x => x.Username == loginData.Username && x.Password == loginData.Password);

            if (user == null)
                return Unauthorized();

            List<Claim> claims = [
                new Claim(JwtRegisteredClaimNames.Sub, user.Username),
                new Claim(JwtRegisteredClaimNames.Email, user.Email),
                new Claim("fullName", user.FullName),
            ];

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(JwtSecretKey));
            var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: JwtIssuer,
                audience: JwtAudience,
                claims: claims,
                expires: DateTime.UtcNow.AddDays(1),
                signingCredentials: credentials
            );

            var tokenString = new JwtSecurityTokenHandler().WriteToken(token);

            return Ok(new { token = tokenString, username = user.Username, email = user.Email });
        }
    }

}
public record LoginData(string Username, string Password);

public record ApplicationUser(string Username, string Password, string Email, string FullName)
{
    public static List<ApplicationUser> Users { get; } = [
        new ApplicationUser("marcin","qqq1234", "marcin@wsiz.edu.pl","Marcin Jagieła"),
        new ApplicationUser("james","qqq1234", "james.bond@mi6.gov.uk","James Bond"),
        new ApplicationUser("mike","qqq1234", "mike@tyson.com","Mike Tyson")
    ];
}
