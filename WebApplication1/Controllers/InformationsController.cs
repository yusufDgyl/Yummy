using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Yummy.WebApi.Dtos.Information;
using Yummy.WebApi.Interfaces;

namespace Yummy.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class InformationsController : ControllerBase
    {
        IGeneralService<AddInformationDto, UpdateInformationDto, GetInformationDto> _informationService;
        public InformationsController(IGeneralService<AddInformationDto, UpdateInformationDto, GetInformationDto> InformationService)
        {
            _informationService = InformationService;
        }
        [HttpGet("GetById")]
        public ActionResult GetById(int id)
        {
            return Ok(_informationService.GetById(id));
        }
        [HttpGet]
        public ActionResult GetAll()
        {
            return Ok(_informationService.GetAll());
        }
        [HttpPost]
        public ActionResult Add(AddInformationDto addInformationDto)
        {
            _informationService.Add(addInformationDto);
            return Ok("Ekleme başarılı!");
        }
        [HttpPut("{id}")]
        public ActionResult Update(UpdateInformationDto updateInformationDto, int id)
        {
            _informationService.Update(updateInformationDto, id);
            return Ok("Güncelleme başarılı!");
        }
        [HttpDelete]
        public ActionResult Delete(int id)
        {
            _informationService.Delete(id);
            return Ok("Silme başarılı");
        }
    }
}
