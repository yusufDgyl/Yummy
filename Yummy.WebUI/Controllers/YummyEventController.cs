using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using Yummy.WebUI.Dtos.YummyEvent;

namespace Yummy.WebUI.Controllers
{
    [Authorize]
    public class YummyEventController : Controller
    {
        private IHttpClientFactory _httpClientFactory;

        public YummyEventController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync("https://localhost:7156/api/YummyEvents");

            if (response.IsSuccessStatusCode)
            {
                var jsonData = await response.Content.ReadAsStringAsync();
                var values = JsonConvert.DeserializeObject<List<YummyEventDto>>(jsonData);
                return View(values);
            }
            return View();
        }
        public async Task<IActionResult> Delete(int id)
        {
            var client = _httpClientFactory.CreateClient();
            var request = await client.DeleteAsync($"https://localhost:7156/api/YummyEvents?id={id}");
            return RedirectToAction("GetAll");
        }
        [HttpGet]
        public async Task<IActionResult> Add()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Add(AddYummyEventDto addYummyEventDto)
        {
            var client = _httpClientFactory.CreateClient();
            var value = JsonConvert.SerializeObject(addYummyEventDto);

            StringContent content = new StringContent(value,System.Text.Encoding.UTF8,"application/json" );
            var request = await client.PostAsync("https://localhost:7156/api/YummyEvents",content);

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
            var response = await client.GetAsync($"https://localhost:7156/api/YummyEvents/GetById?id={id}");

            if (response.IsSuccessStatusCode)
            {
                var jsonData = await response.Content.ReadAsStringAsync();
                var values = JsonConvert.DeserializeObject<UpdateYummyEventDto>(jsonData);
                return View(values);
            }
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Update(UpdateYummyEventDto updateYummyEventDto)
        {
            var client = _httpClientFactory.CreateClient();
            var values = JsonConvert.SerializeObject(updateYummyEventDto);

            StringContent content = new StringContent(values,System.Text.Encoding.UTF8,"application/json" );
            var request = await client.PutAsync($"https://localhost:7156/api/YummyEvents/{updateYummyEventDto.YummyEventId}", content);

            if (request.IsSuccessStatusCode)
            {
                return RedirectToAction("GetAll");
            }

            return View();
        }
    }
}
