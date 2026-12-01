using APIMIddlewareErrorLogHandler.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace APIMIddlewareErrorLogHandler.Services.Authorization
{
    public class AuthorizationService : IAuthorizationService
    {
        private readonly ErrorsHandlerDB _context;
        private readonly IConfiguration _configuration;
        static IConfigurationRoot Configuration = new ConfigurationBuilder().SetBasePath(Directory.GetCurrentDirectory()).AddJsonFile("appsettings.json").Build();

        public AuthorizationService(ErrorsHandlerDB context, IConfiguration configuration)
        {
            _context = context;
            _configuration = configuration;
        }

        public async Task<string> GetToken(int userId)
        {
            try
            {
                return await GenerateToken(userId);
            }
            catch (Exception)
            {
                throw;
            }
        }

        private async Task<string> GenerateToken(int userId)
        {
            try
            {
                var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration.GetValue<string>("JwtSettings:Key")));
                var signingCredential = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
                int toknExpires = int.Parse(_configuration.GetValue<string>("JwtSettings:Expiration"));
                var claims = new ClaimsIdentity();
                User cUser = new User();

                var SUser = _context.User.Where(u => u.IdUser == userId && u.Enable == true).FirstOrDefault();

                if (SUser == null) { return "User not registered."; }
                else if (!SUser.Enable) { return $"User disabled."; }

                cUser.IdUser = SUser.IdUser;
                cUser.Name = SUser.Name;

                claims.AddClaim(new Claim("name", cUser.Name));
                claims.AddClaim(new Claim("userid", cUser.IdUser.ToString()));

                var TokenDescriptor = new SecurityTokenDescriptor
                {
                    Subject = claims,
                    Expires = DateTime.UtcNow.AddMinutes(toknExpires),
                    SigningCredentials = signingCredential
                };

                var tokenHandler = new JwtSecurityTokenHandler();
                var tokenConfig = tokenHandler.CreateToken(TokenDescriptor);

                string tokenCreated = tokenHandler.WriteToken(tokenConfig);

                return await Task.FromResult(tokenCreated);
            }
            catch (Exception) { throw; }
        }

    }
}
