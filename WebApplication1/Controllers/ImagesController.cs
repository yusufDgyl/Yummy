using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Yummy.WebApi.Dtos.Image;
using Yummy.WebApi.Interfaces;

namespace Yummy.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ImagesController : ControllerBase
    {
        IGeneralService<AddImageDto, UpdateImageDto, GetImageDto> _generalService;

        public ImagesController(IGeneralService<AddImageDto, UpdateImageDto, GetImageDto> generalService)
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
        public ActionResult Add(AddImageDto addImageDto)
        {
            _generalService.Add(addImageDto);
            return Ok("Ekleme başarılı!");
        }
        [HttpPut("{id}")]
        public ActionResult Update(UpdateImageDto updateImageDto, int id)
        {
            _generalService.Update(updateImageDto, id);
            return Ok("Güncelleme başarılı!");
        }
        [HttpDelete]
        public ActionResult Delete(int id)
        {
            _generalService.Delete(id);
            return Ok("Silme başarılı");
        }
    }
}
