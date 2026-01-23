using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Yummy.WebApi.Dtos.User;
using Yummy.WebApi.Entities;
using Yummy.WebApi.Interfaces;
using Yummy.WebApi.JWT;
using Yummy.WebApi.Repository;

namespace Yummy.WebApi.Services
{
    public class AuthService : IAuthService
    {
        private readonly JwtSettings _jwtSettings;
        private readonly IGenericRepository<User> _userRepository;

        public AuthService(IOptions<JwtSettings> jwtSettings, IGenericRepository<User> userRepository)
        {
            _jwtSettings = jwtSettings.Value;
            _userRepository = userRepository;
        }
        public string GenerateToken(User user)
        {
            if (_jwtSettings.Key == null) throw new Exception("Jwt ayarlarındaki key değeri null olamaz");

            var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwtSettings.Key));

            var credentials = new SigningCredentials(securityKey,SecurityAlgorithms.HmacSha256);

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.Name,user.UserName),
                new Claim(ClaimTypes.NameIdentifier,user.UserId.ToString()),
                new Claim(ClaimTypes.Role,user.Role)
            };

            var token = new JwtSecurityToken(_jwtSettings.Issuer,
                _jwtSettings.Audience,
                claims,
                expires :DateTime.Now.AddHours(1),
                signingCredentials : credentials
                );

            var tokenString = new JwtSecurityTokenHandler().WriteToken(token);
            return tokenString;

        }
        public User UserControl(LoginUserDto dto)
        {
            var userList = _userRepository.GetAll();
            var validUser = userList.FirstOrDefault(u => u.UserName == dto.UserName && u.Password == dto.Password);
            return validUser == null ? null : validUser;
        }
    }
}
