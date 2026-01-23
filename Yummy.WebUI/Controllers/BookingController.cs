using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Text;
using Yummy.WebUI.Dtos.Booking;
using Yummy.WebUI.Dtos.Category;
using Yummy.WebUI.Dtos.Product;

namespace Yummy.WebUI.Controllers
{
    [Authorize]
    public class BookingController : Controller
    {
        private IHttpClientFactory _httpClientFactory;

        public BookingController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync("https://localhost:7156/api/Bookings");

            if (response.IsSuccessStatusCode)
            {
                var jsonData = await response.Content.ReadAsStringAsync();
                var values = JsonConvert.DeserializeObject<List<BookingDto>>(jsonData);
                return View(values);
            }

            return View();
        }
        public async Task<IActionResult> Delete(int id , int page=1 ,int pageSize = 10,string? sort=null, string? search=null)
        {
            var client = _httpClientFactory.CreateClient();
            var reponse = await client.DeleteAsync("https://localhost:7156/api/Bookings?id=" + id);

            return RedirectToAction("GetPaged", new { page,pageSize, sort, search });

        }
        [HttpGet]
        public IActionResult Add()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Add(AddBookingDto addBookingDto)
        {
            addBookingDto.BookingStatus = "Onay Bekliyor";

            var client = _httpClientFactory.CreateClient();
            var jsonData = JsonConvert.SerializeObject(addBookingDto);

            StringContent content = new StringContent(jsonData, Encoding.UTF8, "application/json");
            var response = await client.PostAsync("https://localhost:7156/api/Bookings", content);

            if (response.IsSuccessStatusCode)
            {
                return RedirectToAction("GetPaged");
            }

            return View();
        }
        [HttpPost]
        public async Task<IActionResult> AddWithForm(AddBookingDto addBookingDto)
        {
            addBookingDto.BookingStatus = "Onay Bekliyor";

            var client = _httpClientFactory.CreateClient();
            var jsonData = JsonConvert.SerializeObject(addBookingDto);

            StringContent content = new StringContent(jsonData, Encoding.UTF8, "application/json");
            var response = await client.PostAsync("https://localhost:7156/api/Bookings", content);

            return RedirectToAction("Index","Default");
        }
        [HttpGet]
        public async Task<IActionResult> Update(int id)
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync($"https://localhost:7156/api/Bookings/GetById?id={id}");
            if (response.IsSuccessStatusCode)
            {
                var jsonData = await response.Content.ReadAsStringAsync();
                var value = JsonConvert.DeserializeObject<UpdateBookingDto>(jsonData);
                return View(value);
            }
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Update(UpdateBookingDto updateBookingDto)
        {
            var client = _httpClientFactory.CreateClient();
            var jsonData = JsonConvert.SerializeObject(updateBookingDto);

            StringContent content = new StringContent(jsonData, Encoding.UTF8, "application/json");
            var response = await client.PutAsync($"https://localhost:7156/api/Bookings/{updateBookingDto.BookingId}", content);

            if (response.IsSuccessStatusCode)
            {
                return RedirectToAction("GetPaged");
            }
            return View();
        }
		[HttpGet]
		public async Task<IActionResult> GetPaged(int page = 1, string? sort = null, string? search = null)
		{
			var client = _httpClientFactory.CreateClient();
			var response = await client.GetAsync($"https://localhost:7156/api/Bookings/GetPaged?page={page}&pageSize=10&sort={sort}&search={search}");

			var json = await response.Content.ReadAsStringAsync();
			var result = JsonConvert.DeserializeObject<GetPagedBooking>(json);

			return View(result);
		}
        public async Task<IActionResult> Accept(int id , int page = 1)
        {
            await UpdateStatus(id, "Onaylandı");
            TempData["Message"] = "Rezervasyon onaylandı.";
            return RedirectToAction("GetPaged", new { page });
        }
        public async Task<IActionResult> Wait(int id, int page = 1)
        {
            await UpdateStatus(id, "Onay Bekliyor");
            TempData["Message"] = "Rezervasyon beklemeye alındı.";
            return RedirectToAction("GetPaged", new { page });
        }

        public async Task<IActionResult> Cancel(int id, int page = 1)
        {
            await UpdateStatus(id, "İptal Edildi");
            TempData["Message"] = "Rezervasyon iptal edildi.";
            return RedirectToAction("GetPaged", new { page });
        }
        // ORTAK METOT
        private async Task UpdateStatus(int id, string status)
        {
            var client = _httpClientFactory.CreateClient();

            var json = JsonConvert.SerializeObject(new { BookingStatus = status });

            StringContent content = new StringContent(json, Encoding.UTF8, "application/json");

            await client.PutAsync($"https://localhost:7156/api/Bookings/ChangeStatus/{id}", content);
        }
    }
}
