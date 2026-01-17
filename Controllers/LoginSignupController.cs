using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using WebApis.Data;
using WebApis.Model;

namespace WebApis.Controllers
{
    
    [ApiController]
    public class LoginSignupController : ControllerBase
    {
        private readonly ApiDbContext _Db;
        private readonly IConfiguration _config;
        public LoginSignupController(ApiDbContext db, IConfiguration config)
        {
            _Db = db;
            _config = config;
        }

        [HttpPost]
        [Route("api/LoginSignupController/Login")]
        public IActionResult Login (string UserName , string Password)
        {
            var user = _Db.tblUserDetails.FirstOrDefault(x => x.UserName == UserName && x.Password == Password);
            if (user == null)
            {

                return Unauthorized("Invalid UserName or Password");
            }
            string token = GenerateToken(user);

            return Ok(new { token });


        }

        private string GenerateToken(UsersEntity user)
        {
            var claims = new[]
            {
                new Claim(ClaimTypes.NameIdentifier, user.UserId.ToString()),   
                new Claim(ClaimTypes.Name, user.UserName),
                new Claim(ClaimTypes.Role, user.Role)          
            };

            var key = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(_config["Jwt:Key"])
            );

            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: _config["Jwt:Issuer"],
                audience: _config["Jwt:Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddHours(1),
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
