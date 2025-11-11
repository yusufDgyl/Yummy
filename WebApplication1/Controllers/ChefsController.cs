using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Yummy.WebApi.Dtos.Chef;
using Yummy.WebApi.Dtos.Feature;
using Yummy.WebApi.Interfaces;

namespace Yummy.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ChefsController : ControllerBase
    {
        IGeneralService<AddChefDto,UpdateChefDto,GetChefDto> _chefService;
        public ChefsController(IGeneralService<AddChefDto, UpdateChefDto, GetChefDto> chefService)
        {
            _chefService = chefService;
        }
        [HttpGet("GetById")]
        public ActionResult GetById(int id)
        {
            return Ok(_chefService.GetById(id));
        }
        [HttpGet]
        public ActionResult GetAll()
        {
            return Ok(_chefService.GetAll());
        }
        [HttpPost]
        public ActionResult Add(AddChefDto addChefDto)
        {
            _chefService.Add(addChefDto);
            return Ok("Ekleme başarılı!");
        }
        [HttpPut("{id}")]
        public ActionResult Update(UpdateChefDto updateChefDto, int id)
        {
            _chefService.Update(updateChefDto, id);
            return Ok("Güncelleme başarılı!");
        }
        [HttpDelete]
        public ActionResult Delete(int id)
        {
            _chefService.Delete(id);
            return Ok("Silme başarılı");
        }
    }
}
