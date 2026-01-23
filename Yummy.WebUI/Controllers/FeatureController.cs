using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Text;
using Yummy.WebUI.Dtos.Feature;

namespace Yummy.WebUI.Controllers
{
    [Authorize]
    public class FeatureController : Controller
    {
        public IHttpClientFactory _httpClientFactory;

        public FeatureController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync("https://localhost:7156/api/Features");

            if (response.IsSuccessStatusCode)
            {
                var jsonData = await response.Content.ReadAsStringAsync();
                var values = JsonConvert.DeserializeObject<List<FeatureDto>>(jsonData);
                return View(values);
            }

            return View();
        }
        [HttpGet]
        public async Task<IActionResult> Add()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Add(AddFeatureDto addFeatureDto)
        {
            var client = _httpClientFactory.CreateClient();
            var values = JsonConvert.SerializeObject(addFeatureDto);

            StringContent content = new StringContent(values, Encoding.UTF8, "application/json");
            var request = await client.PostAsync("https://localhost:7156/api/Features", content);

            if (request.IsSuccessStatusCode)
            {
                return RedirectToAction("GetAll");
            }

            return View();
        }
        [HttpGet]
        public async Task<IActionResult> Update(int id)
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync($"https://localhost:7156/api/Features/GetById?id={id}");

            if (response.IsSuccessStatusCode)
            {
                var jsonData = await response.Content.ReadAsStringAsync();
                var values = JsonConvert.DeserializeObject<UpdateFeatureDto>(jsonData);
                return View(values);
            }

            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Update(UpdateFeatureDto updateFeatureDto)
        {
            var client = _httpClientFactory.CreateClient();
            var values = JsonConvert.SerializeObject(updateFeatureDto);

            StringContent content = new StringContent(values, Encoding.UTF8, "application/json");
            var request = await client.PutAsync($"https://localhost:7156/api/Features/{updateFeatureDto.FeatureId}", content);
            
            if (request.IsSuccessStatusCode)
            {
                return RedirectToAction("GetAll");
            }

            return View();
        }
        public async Task<IActionResult> Delete(int id)
        {
            var client = _httpClientFactory.CreateClient();
            var request = await client.DeleteAsync($"https://localhost:7156/api/Features?id={id}");
            return RedirectToAction("GetAll");
        }
    }
}
