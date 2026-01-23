using Yummy.WebApi.Dtos.User;
using Yummy.WebApi.Entities;

namespace Yummy.WebApi.Interfaces
{
    public interface IAuthService
    {
        public string GenerateToken(User user);
        public User UserControl(LoginUserDto dto);
    }
}
