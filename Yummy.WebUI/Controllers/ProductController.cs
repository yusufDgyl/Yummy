using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Newtonsoft.Json;
using System.Text;
using Yummy.WebUI.Dtos.Category;
using Yummy.WebUI.Dtos.Product;

namespace Yummy.WebUI.Controllers
{
    [Authorize]
    public class ProductController : Controller
    {
        private IHttpClientFactory _httpClientFactory;

        public ProductController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync("https://localhost:7156/api/Products");

            if (response.IsSuccessStatusCode)
            {
                var jsonData = await response.Content.ReadAsStringAsync();
                var values = JsonConvert.DeserializeObject<List<ProductDto>>(jsonData);
                return View(values);
            }

            return View();
        }
        public async Task<IActionResult> Delete(int id)
        {
            var client = _httpClientFactory.CreateClient();
            var reponse = await client.DeleteAsync("https://localhost:7156/api/Products?id=" + id);
            return RedirectToAction("GetAll");
        }
        [HttpGet]
        public async Task<IActionResult> Add()
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync("https://localhost:7156/api/Categories");

            if (response.IsSuccessStatusCode)
            {
                var jsonData = await response.Content.ReadAsStringAsync();
                var values = JsonConvert.DeserializeObject<List<CategoryDto>>(jsonData);

                List<SelectListItem> categoryValues = (from x in values
                                      select new SelectListItem
                                      {
                                          Text = x.Name,
                                          Value = x.CategoryId.ToString()
                                      }).ToList();

                ViewBag.CategoryValues = categoryValues;
                return View();
            }

            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Add(AddProductDto addProductDto)
        {
			
			var client = _httpClientFactory.CreateClient();
            var jsonData = JsonConvert.SerializeObject(addProductDto);

            StringContent content = new StringContent(jsonData, Encoding.UTF8, "application/json");
            var response = await client.PostAsync("https://localhost:7156/api/Products", content);

            if (response.IsSuccessStatusCode)
            {
                return RedirectToAction("GetAll");
            }

            return View();
        }
        [HttpGet]
        public async Task<IActionResult> Update(int id)
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync("https://localhost:7156/api/Categories");

            if (response.IsSuccessStatusCode)
            {
                var jsonData = await response.Content.ReadAsStringAsync();
                var values = JsonConvert.DeserializeObject<List<CategoryDto>>(jsonData);

                List<SelectListItem> categoryValues = (from x in values
                                                       select new SelectListItem
                                                       {
                                                           Text = x.Name,
                                                           Value = x.CategoryId.ToString()
                                                       }).ToList();

                ViewBag.CategoryValues = categoryValues;
            }


            var client2 = _httpClientFactory.CreateClient();
            var response2 = await client2.GetAsync($"https://localhost:7156/api/Products/GetById?id={id}");
            if (response2.IsSuccessStatusCode)
            {
                var jsonData = await response2.Content.ReadAsStringAsync();
                var value = JsonConvert.DeserializeObject<UpdateProductDto>(jsonData);
                return View(value);
            }




            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Update(UpdateProductDto updateProductDto)
        {
            var client = _httpClientFactory.CreateClient();
            var jsonData = JsonConvert.SerializeObject(updateProductDto);

            StringContent content = new StringContent(jsonData, Encoding.UTF8, "application/json");
            var response = await client.PutAsync($"https://localhost:7156/api/Products/{updateProductDto.ProductId}", content);

            if (response.IsSuccessStatusCode)
            {
                return RedirectToAction("GetAll");
            }
            return View();
        }
		[HttpGet]
		public async Task<IActionResult> GetPaged(int page = 1 , int? categoryId = null)
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync($"https://localhost:7156/api/Products/GetPaged?page={page}&pageSize=10&categoryId={categoryId}");

            var json = await response.Content.ReadAsStringAsync();
            var result = JsonConvert.DeserializeObject<GetPagedProduct>(json);

            var catResponse = await client.GetAsync("https://localhost:7156/api/Categories");
            var catJson = await catResponse.Content.ReadAsStringAsync();
            ViewBag.Categories = JsonConvert.DeserializeObject<List<CategoryDto>>(catJson);

            return View(result);
        }
    }
}
