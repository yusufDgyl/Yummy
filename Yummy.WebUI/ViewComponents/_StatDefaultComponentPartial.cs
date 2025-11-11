using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using Yummy.WebUI.Dtos.Stat;

namespace Yummy.WebUI.ViewComponents
{
    public class _StatDefaultComponentPartial : ViewComponent
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public _StatDefaultComponentPartial(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }
        public async Task<IViewComponentResult> InvokeAsync()
        {
            var client = _httpClientFactory.CreateClient();
            var reponse = await client.GetAsync("https://localhost:7156/api/Stats");

            if (reponse.IsSuccessStatusCode)
            {
                var jsonData = await reponse.Content.ReadAsStringAsync();
                var values = JsonConvert.DeserializeObject<StatDto>(jsonData);
                return View(values);
            }


            return View();

        }
    }
}
