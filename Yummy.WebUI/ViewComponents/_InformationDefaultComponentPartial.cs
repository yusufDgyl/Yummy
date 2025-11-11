using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using Yummy.WebUI.Dtos.Information;

namespace Yummy.WebUI.ViewComponents
{
    public class _InformationDefaultComponentPartial : ViewComponent
    {
        public IHttpClientFactory _httpClientFactort;

        public _InformationDefaultComponentPartial(IHttpClientFactory httpClientFactort)
        {
            _httpClientFactort = httpClientFactort;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var client = _httpClientFactort.CreateClient();
            var response = await client.GetAsync("https://localhost:7156/api/Informations");

            if (response.IsSuccessStatusCode)
            {
                var jsonData = await response.Content.ReadAsStringAsync();
                var values = JsonConvert.DeserializeObject<List<InformationDto>>(jsonData);
                return View(values);
            }

            return View();
        }
    }
}
