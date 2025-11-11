using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Yummy.WebApi.Dtos.Feature;
using Yummy.WebApi.Interfaces;

namespace Yummy.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FeaturesController : ControllerBase
    {
        IGeneralService<AddFeatureDto,UpdateFeatureDto,GetFeatureDto> _featureService;
        public FeaturesController(IGeneralService<AddFeatureDto, UpdateFeatureDto, GetFeatureDto> featureService)
        {
            _featureService = featureService;
        }
        [HttpGet("GetById")]
        public ActionResult GetById(int id)
        {
            return Ok(_featureService.GetById(id));
        }
        [HttpGet]
        public ActionResult GetAll()
        {
            return Ok(_featureService.GetAll());
        }
        [HttpPost]
        public ActionResult Add(AddFeatureDto addFeatureDto)
        {
            _featureService.Add(addFeatureDto);
            return Ok("Ekleme başarılı!");
        }
        [HttpPut("{id}")]
        public ActionResult Update(UpdateFeatureDto updateFeatureDto, int id)
        {
            _featureService.Update(updateFeatureDto, id);
            return Ok("Güncelleme başarılı!");
        }
        [HttpDelete]
        public ActionResult Delete(int id)
        {
            _featureService.Delete(id);
            return Ok("Silme başarılı");
        }
    }
}
