using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Text;
using Yummy.WebUI.Dtos.Message;

namespace Yummy.WebUI.Controllers
{
    [Authorize]
    public class MessageController : Controller
	{
		private IHttpClientFactory _httpClientFactory;

		public MessageController(IHttpClientFactory httpClientFactory)
		{
			_httpClientFactory = httpClientFactory;
		}

		[HttpGet]
		public async Task<IActionResult> GetAll()
		{
			var client = _httpClientFactory.CreateClient();
			var response = await client.GetAsync("https://localhost:7156/api/Messages");

			if (response.IsSuccessStatusCode)
			{
				var jsonData = await response.Content.ReadAsStringAsync();
				var values = JsonConvert.DeserializeObject<List<MessageDto>>(jsonData);
				return View(values);
			}

			return View();
		}
		public IActionResult ViewDetail()
		{
			return View();
		}
		public async Task<IActionResult> Delete(int id)
		{
			var client = _httpClientFactory.CreateClient();
			var reponse = await client.DeleteAsync("https://localhost:7156/api/Messages?id=" + id);
			return RedirectToAction("GetAll");
		}
		[HttpGet]
		public IActionResult Add()
		{
			return View();
		}
		[HttpPost]
		public async Task<IActionResult> Add(AddMessageDto addMessageDto)
		{
			addMessageDto.IsRead = false;
			addMessageDto.SendDate = DateTime.Now;

			var client = _httpClientFactory.CreateClient();
			var jsonData = JsonConvert.SerializeObject(addMessageDto);

			StringContent content = new StringContent(jsonData, Encoding.UTF8, "application/json");
			var response = await client.PostAsync("https://localhost:7156/api/Messages", content);

			if (response.IsSuccessStatusCode)
			{
				return RedirectToAction("GetAll");
			}

            return View();
        }
        [HttpPost]
        [AllowAnonymous]
        public async Task<IActionResult> AddWithForm([FromBody] AddMessageDto addMessageDto)
        {
			try
			{
				addMessageDto.IsRead = false;
				addMessageDto.SendDate = DateTime.Now;

				var client = _httpClientFactory.CreateClient();
				var jsonData = JsonConvert.SerializeObject(addMessageDto);

				StringContent content = new StringContent(jsonData, Encoding.UTF8, "application/json");
				var response = await client.PostAsync("https://localhost:7156/api/Messages", content);

				Console.WriteLine(addMessageDto.NameSurname);
				Console.WriteLine(addMessageDto.Email);
				Console.WriteLine(addMessageDto.MessageDetails);
				Console.WriteLine(addMessageDto.Subject);

				if (response.IsSuccessStatusCode)
				{
					var result = await response.Content.ReadAsStringAsync();
                    return Json(new { success = true, message = "Mesajınız başarıyla gönderildi."});

                    //return Content(result, "application/json");
				}

				return Json(new{success = false, message = "API isteği başarısız oldu." , statusCode = response.StatusCode , detail = content });
            }
			catch (Exception ex)
			{
                return Json(new { success = false, message = "Sunucu hatası", detail = ex.Message });
            }
        }
        [HttpGet]
		public async Task<IActionResult> Update(int id)
		{
			var client = _httpClientFactory.CreateClient();
			var response = await client.GetAsync($"https://localhost:7156/api/Messages/GetById?id={id}");
			if (response.IsSuccessStatusCode)
			{
				var jsonData = await response.Content.ReadAsStringAsync();
				var value = JsonConvert.DeserializeObject<UpdateMessageDto>(jsonData);
				return View(value);
			}
			return View();
		}
		[HttpPost]
		public async Task<IActionResult> Update(UpdateMessageDto updateMessageDto)
		{
			var client = _httpClientFactory.CreateClient();
			var jsonData = JsonConvert.SerializeObject(updateMessageDto);

			StringContent content = new StringContent(jsonData, Encoding.UTF8, "application/json");
			var response = await client.PutAsync($"https://localhost:7156/api/Messages/{updateMessageDto.MessageId}", content);

			if (response.IsSuccessStatusCode)
			{
				return RedirectToAction("GetAll");
			}
			return View();
		}
	}
}
