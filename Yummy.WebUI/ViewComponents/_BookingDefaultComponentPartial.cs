using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Text;
using Yummy.WebUI.Dtos.Booking;

namespace Yummy.WebUI.ViewComponents
{
	public class _BookingDefaultComponentPartial : ViewComponent
	{
		public IHttpClientFactory _httpClientFactory;

		public _BookingDefaultComponentPartial(IHttpClientFactory httpClientFactory)
		{
			_httpClientFactory = httpClientFactory;
		}
		public async Task<IViewComponentResult> InvokeAsync()
		{

            return View();
        }

		
	}
}
