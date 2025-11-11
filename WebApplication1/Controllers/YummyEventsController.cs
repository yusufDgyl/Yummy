using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Yummy.WebApi.Dtos.Testimonial;
using Yummy.WebApi.Dtos.YummyEvent;
using Yummy.WebApi.Interfaces;
using Yummy.WebApi.Services;

namespace Yummy.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class YummyEventsController : ControllerBase
    {
        IGeneralService<AddYummyEventDto, UpdateYummyEventDto, GetYummyEventDto> _generalService;

        public YummyEventsController(IGeneralService<AddYummyEventDto, UpdateYummyEventDto, GetYummyEventDto> generalService)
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
        public ActionResult Add(AddYummyEventDto addFeatureDto)
        {
            _generalService.Add(addFeatureDto);
            return Ok("Ekleme başarılı!");
        }
        [HttpPut("{id}")]
        public ActionResult Update(UpdateYummyEventDto updateFeatureDto, int id)
        {
            _generalService.Update(updateFeatureDto, id);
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
