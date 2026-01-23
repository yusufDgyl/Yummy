using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Yummy.WebApi.Dtos.About;
using Yummy.WebApi.Dtos.User;
using Yummy.WebApi.Entities;
using Yummy.WebApi.Interfaces;
using Yummy.WebApi.Services;

namespace Yummy.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController : ControllerBase
    {
        IGeneralService<AddUserDto, UpdateUserDto, GetUserDto> _generalService;
        IAuthService _authService;

        public UsersController(IGeneralService<AddUserDto, UpdateUserDto, GetUserDto> generalService, IAuthService authService)
        {
            _generalService = generalService;
            _authService = authService;
        }
        [HttpGet("GetById")]
        public ActionResult GetById(int id)
        {
            return Ok(_generalService.GetById(id));
        }
        [HttpGet]
        public ActionResult GetAll()
        {
            return Ok(_generalService.GetAll());
        }
        [HttpPost]
        public ActionResult Add(AddUserDto addUserDto)
        {
            _generalService.Add(addUserDto);
            return Ok("Ekleme başarılı!");
        }
        [HttpPut("{id}")]
        public ActionResult Update(UpdateUserDto updateUserDto, int id)
        {
            _generalService.Update(updateUserDto, id);
            return Ok("Güncelleme başarılı!");
        }
        [HttpDelete]
        public ActionResult Delete(int id)
        {
            _generalService.Delete(id);
            return Ok("Silme başarılı");
        }
        [HttpPost("login")]
        public IActionResult Login(LoginUserDto dto)
        {
            var user =_authService.UserControl(dto);
            if (user == null) return Unauthorized();

            var token =_authService.GenerateToken(user);

            Response.Cookies.Append("jwtToken", token, new CookieOptions
            {
                HttpOnly = true,
                Secure = true,
                SameSite = SameSiteMode.Strict,
                Expires = DateTime.Now.AddHours(1)
            });

            return Ok(new {token});

        }
    }
}
