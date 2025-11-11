using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace Yummy.WebUI.ViewComponents._DashboardDefaultComponents
{
	public class _DashboardWidgetDefaultComponentPartial : ViewComponent
	{
		private readonly IHttpClientFactory _httpClientFactory;

		public _DashboardWidgetDefaultComponentPartial(IHttpClientFactory httpClientFactory)
		{
			_httpClientFactory = httpClientFactory;
		}

		public async Task<IViewComponentResult> InvokeAsync()
		{
			Random random = new Random();
			var r1 = random.Next(0,35);
			var r2 = random.Next(0,35);
			var r3 = random.Next(0,35);
			var r4 = random.Next(0,35);

			ViewBag.TotalBooking = await ClientResponse("https://localhost:7156/api/Bookings/GetBookingCount");
			ViewBag.r1 = r1;
			ViewBag.TotalCustomers = await ClientResponse("https://localhost:7156/api/Bookings/GetCustomerCount");
			ViewBag.r2 = r2;
			ViewBag.TotalPendingBookings = await ClientResponse("https://localhost:7156/api/Bookings/GetPendingBookingsCount");
			ViewBag.r3 = r3;
			ViewBag.TotalApprovedBookings = await ClientResponse("https://localhost:7156/api/Bookings/GetApprovedBookingsCount");
			ViewBag.r4 = r4;

			return View();
		}
		public async Task<string> ClientResponse(string request)
		{
			var client = _httpClientFactory.CreateClient();
			var response = await client.GetAsync(request);

			if (response.IsSuccessStatusCode)
			{
				var jsonData = await response.Content.ReadAsStringAsync();
				var values = JsonConvert.DeserializeObject<string>(jsonData);
				Console.WriteLine(values);
				return values;
			}
			return "";

		}
	}
}
