using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Yummy.WebApi.Dtos.Feature;
using Yummy.WebApi.Dtos.Product;
using Yummy.WebApi.Interfaces;
using Yummy.WebApi.Services;

namespace Yummy.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController : ControllerBase
    {
        IGeneralService<AddProductDto, UpdateProductDto, GetProductDto> _generalService;

        public ProductsController(IGeneralService<AddProductDto, UpdateProductDto, GetProductDto> generalService)
        {
            _generalService = generalService;
        }
        [HttpGet("GetById")]
        public ActionResult GetById(int id)
        {
            return Ok(_generalService.GetById(id));
        }
        [HttpGet]
        public ActionResult GetAll()
        {
            return Ok(_generalService.GetAll());
        }
        [HttpPost]
        public ActionResult Add(AddProductDto addProductDto)
        {
            _generalService.Add(addProductDto);
            return Ok("Ekleme başarılı!");
        }
        [HttpPut("{id}")]
        public ActionResult Update(UpdateProductDto updateProductDto, int id)
        {
            _generalService.Update(updateProductDto, id);
            return Ok("Güncelleme başarılı!");
        }
        [HttpDelete]
        public ActionResult Delete(int id)
        {
            _generalService.Delete(id);
            return Ok("Silme başarılı");
        }
        [HttpGet("GetPaged")]
        public IActionResult GetPaged(int page = 1, int pageSize = 10 , int? categoryId = null)
        {
            var products = _generalService.GetAll().AsQueryable();

            if (categoryId != null)
            {
                products = products.Where(x => x.CategoryId == categoryId);
            }

			var totalCount = products.Count();


			var pagedData = products.Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();


            return Ok(new
            {
                Data = pagedData,
                TotalCount = totalCount,
                Page = page,
                PageSize = pageSize,
                CategoryId = categoryId
            });
        }
    }
}
