using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Yummy.WebApi.Dtos.Category;
using Yummy.WebApi.Dtos.Chef;
using Yummy.WebApi.Dtos.Feature;
using Yummy.WebApi.Interfaces;

namespace Yummy.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoriesController : ControllerBase
    {
        IGeneralService<AddCategoryDto, UpdateCategoryDto, GetCategoryDto> _categoriesService;
        public CategoriesController(IGeneralService<AddCategoryDto, UpdateCategoryDto, GetCategoryDto> categoriesService)
        {
            _categoriesService = categoriesService;
        }
        [HttpGet("GetById")]
        public ActionResult GetById(int id)
        {
            return Ok(_categoriesService.GetById(id));  
        }
        [HttpGet]
        public ActionResult GetAll()
        {
            return Ok(_categoriesService.GetAll());
        }
        [HttpPost]
        public ActionResult Add(AddCategoryDto addChefDto)
        {
            _categoriesService.Add(addChefDto);
            return Ok("Ekleme başarılı!");
        }
        [HttpPut("{id}")]
        public ActionResult Update(UpdateCategoryDto updateChefDto, int id)
        {
            _categoriesService.Update(updateChefDto, id);
            return Ok("Güncelleme başarılı!");
        }
        [HttpDelete]
        public ActionResult Delete(int id)
        {
            _categoriesService.Delete(id);
            return Ok("Silme başarılı");
        }
    }
}
