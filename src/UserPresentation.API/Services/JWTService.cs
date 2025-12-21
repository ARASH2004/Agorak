using Contract.Dtos.UsersDtos.ReadDtos;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace UserPresentation.API.Services
{
    public class JWTService
    {
        private readonly string _key;
        private readonly JwtSecurityTokenHandler _jwtSecurityTokenHandler;

        public JWTService(IConfiguration configuration,JwtSecurityTokenHandler jwtSecurityTokenHandler)
        {
            _key = configuration["jwt:key"];
            _jwtSecurityTokenHandler = jwtSecurityTokenHandler;
        }
        public string GenerateToken(LoginReadDto User)
        {
       
            var key = Encoding.ASCII.GetBytes(_key);

        
            var tokenHandler = new JwtSecurityTokenHandler();

            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(new[]
                {
        
            new Claim(ClaimTypes.Name, User.UserName),
            new Claim(ClaimTypes.NameIdentifier, User.UserId.ToString())
       
        }),

              
                Expires = DateTime.UtcNow.AddHours(24),

             
                SigningCredentials = new SigningCredentials(
                    new SymmetricSecurityKey(key),
                    SecurityAlgorithms.HmacSha256Signature
                )
            };

            var token = tokenHandler.CreateToken(tokenDescriptor);

            return tokenHandler.WriteToken(token);
        }


    }
}

