using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Text;
using Yummy.WebUI.Dtos.Information;

namespace Yummy.WebUI.Controllers
{
    [Authorize]
    public class InformationController : Controller
	{
		public IHttpClientFactory _httpClientFactory;

		public InformationController(IHttpClientFactory httpClientFactory)
		{
			_httpClientFactory = httpClientFactory;
		}

		[HttpGet]
		public async Task<IActionResult> GetAll()
		{
			var client = _httpClientFactory.CreateClient();
			var response = await client.GetAsync("https://localhost:7156/api/Informations");

			if (response.IsSuccessStatusCode)
			{
				var jsonData = await response.Content.ReadAsStringAsync();
				var values = JsonConvert.DeserializeObject<List<InformationDto>>(jsonData);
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
		public async Task<IActionResult> Add(AddInformationDto addInformationDto)
		{
			var client = _httpClientFactory.CreateClient();
			var values = JsonConvert.SerializeObject(addInformationDto);

			StringContent content = new StringContent(values, Encoding.UTF8, "application/json");
			var request = await client.PostAsync("https://localhost:7156/api/Informations", content);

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
			var response = await client.GetAsync($"https://localhost:7156/api/Informations/GetById?id={id}");

			if (response.IsSuccessStatusCode)
			{
				var jsonData = await response.Content.ReadAsStringAsync();
				var values = JsonConvert.DeserializeObject<UpdateInformationDto>(jsonData);
				return View(values);
			}

			return View();
		}
		[HttpPost]
		public async Task<IActionResult> Update(UpdateInformationDto updateInformationDto)
		{
			var client = _httpClientFactory.CreateClient();
			var values = JsonConvert.SerializeObject(updateInformationDto);

			StringContent content = new StringContent(values, Encoding.UTF8, "application/json");
			var request = await client.PutAsync($"https://localhost:7156/api/Informations/{updateInformationDto.InformationId}", content);

			if (request.IsSuccessStatusCode)
			{
				return RedirectToAction("GetAll");
			}

			return View();
		}
		public async Task<IActionResult> Delete(int id)
		{
			var client = _httpClientFactory.CreateClient();
			var request = await client.DeleteAsync($"https://localhost:7156/api/Informations?id={id}");
			return RedirectToAction("GetAll");
		}
	}
}
