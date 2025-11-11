using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Net.Http;
using Yummy.WebUI.Dtos.Booking;
using Yummy.WebUI.Models;

namespace Yummy.WebUI.ViewComponents._DashboardDefaultComponents
{
	public class _DashboardMainChartDefaultComponentPartial : ViewComponent
	{
        private readonly IHttpClientFactory _httpClientFactory;

        public _DashboardMainChartDefaultComponentPartial(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        public async Task<IViewComponentResult> InvokeAsync()
		{
            var client = _httpClientFactory.CreateClient();
            client.BaseAddress = new Uri("https://localhost:7156"); // API adresin burası olacak

            var response = await client.GetAsync("api/Bookings/GetBookingStats");
            var json = await response.Content.ReadAsStringAsync();

            var data = JsonConvert.DeserializeObject<List<BookingChartDto>>(json);

            return View(data);

		}
	}
}
