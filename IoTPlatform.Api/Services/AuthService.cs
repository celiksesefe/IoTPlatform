using System.IdentityModel.Tokens.Jwt;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using IoTPlatform.Api.Data;
using IoTPlatform.Api.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace IoTPlatform.Api.Services
{
    public class AuthService
    {
        private readonly AppDbContext _context;
        private readonly JwtSettings _jwtSettings;

        public AuthService(AppDbContext context, IOptions<JwtSettings> jwtSettings)
        {
            _context = context;
            _jwtSettings = jwtSettings.Value;
        }

        public async Task<(bool Success, string Message, User User)> RegisterUserAsync(UserRegisterRequest request)
        {
            
            if (await _context.Users.AnyAsync(u => u.Username == request.Username))
            {
                return (false, "Username is already taken", null);
            }

          
            if (await _context.Users.AnyAsync(u => u.Email == request.Email))
            {
                return (false, "Email is already registered", null);
            }

            // Hash the password
            var passwordHash = BCrypt.Net.BCrypt.HashPassword(request.Password);

            // yeni kullanıcı oluşur
            var user = new User
            {
                Username = request.Username,
                Email = request.Email,
                PasswordHash = passwordHash,
                Role = "User" 
            };

            await _context.Users.AddAsync(user);
            await _context.SaveChangesAsync();

            return (true, "User registered successfully", user);
        }

        public async Task<(bool Success, string Message, UserLoginResponse Response)> LoginAsync(UserLoginRequest request)
        {
            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.Username == request.Username);

            if (user == null)
            {
                return (false, "Invalid username or password", null);
            }

            
            if (!BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash))
            {
                return (false, "Invalid username or password", null);
            }

            // jwt token üretilir
            var token = GenerateJwtToken(user);

            return (true, "Login successful", new UserLoginResponse
            {
                Token = token,
                Username = user.Username,
                Expiration = DateTime.UtcNow.AddMinutes(_jwtSettings.ExpirationMinutes)
            });
        }

        private string GenerateJwtToken(User user)
        {
            var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwtSettings.Key));
            var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

            var claims = new[]
            {
                new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
                new Claim(JwtRegisteredClaimNames.UniqueName, user.Username),
                new Claim(ClaimTypes.Role, user.Role),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
            };

            var token = new JwtSecurityToken(
                issuer: _jwtSettings.Issuer,
                audience: _jwtSettings.Audience,
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(_jwtSettings.ExpirationMinutes),
                signingCredentials: credentials
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}