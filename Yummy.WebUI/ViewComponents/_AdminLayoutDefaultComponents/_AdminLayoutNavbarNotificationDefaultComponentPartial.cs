using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using Yummy.WebUI.Dtos.Notification;

namespace Yummy.WebUI.ViewComponents._AdminLayoutDefaultComponents
{
    public class _AdminLayoutNavbarNotificationDefaultComponentPartial : ViewComponent
    {
        public IHttpClientFactory _httpClientFactory;

        public _AdminLayoutNavbarNotificationDefaultComponentPartial(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }
        public async Task<IViewComponentResult> InvokeAsync()
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync("https://localhost:7156/Notifications/GetMessageByUnread");

            if (response.IsSuccessStatusCode)
            {
                var jsonData = await response.Content.ReadAsStringAsync();
                var values = JsonConvert.DeserializeObject<List<NotificationDto>>(jsonData);
                return View(values);    
            }
            return View();  
        }
    }
}
