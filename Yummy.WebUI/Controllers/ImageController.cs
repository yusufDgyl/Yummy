using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using Yummy.WebUI.Dtos.Image;

namespace Yummy.WebUI.Controllers
{
    [Authorize]
    public class ImageController : Controller
    {
        public IHttpClientFactory _httpClientFactory;

        public ImageController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync("https://localhost:7156/api/Images");

            if (response.IsSuccessStatusCode)
            {
                var jsonData = await response.Content.ReadAsStringAsync();
                var values = JsonConvert.DeserializeObject<List<ImageDto>>(jsonData);
                return View(values);
            }
            return View();
        }
        [HttpGet]
        public IActionResult Add()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Add(AddImageDto addImageDto)
        {
            var client = _httpClientFactory.CreateClient();
            var values = JsonConvert.SerializeObject(addImageDto);

            var content = new StringContent(values,System.Text.Encoding.UTF8,"application/json");
            var request = await client.PostAsync("https://localhost:7156/api/Images", content);

            if (request.IsSuccessStatusCode)
            {
                return RedirectToAction("GetAll");
            }
            return View();
        }
    }
}
