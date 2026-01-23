using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Yummy.WebUI.Models;

namespace Yummy.WebUI.Controllers
{
    public class AdminLoginController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public AdminLoginController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;

        }
        [HttpPost]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            var client = _httpClientFactory.CreateClient();
            var jsonData = JsonConvert.SerializeObject(model);

            var content = new StringContent(jsonData,Encoding.UTF8,"application/json");

            var response = await client.PostAsync("https://localhost:7156/api/Users/login", content);

            Console.WriteLine(response.Content.ReadAsStringAsync());

            if (!response.IsSuccessStatusCode)
            {
                ModelState.AddModelError("", "Kullanıcı adı ve şifre hatalı!");
                return View(model);
            }

            var responseData = await response.Content.ReadAsStringAsync();
            dynamic result = JsonConvert.DeserializeObject(responseData);

            string token = result.token;

            // Token'dan claim çıkarma işlemi

            var handler = new JwtSecurityTokenHandler();
            var jwt = handler.ReadJwtToken(token);
			var claims = jwt.Claims;

            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            var principal = new ClaimsPrincipal(identity);

            await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal);

            return RedirectToAction("Index","Dashboard");
        }
        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }
        [HttpGet]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);

            return RedirectToAction("Login", "AdminLogin");
        }
    }
}
