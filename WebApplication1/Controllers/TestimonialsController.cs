using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Yummy.WebApi.Dtos.Testimonial;
using Yummy.WebApi.Interfaces;
using Yummy.WebApi.Services;

namespace Yummy.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TestimonialsController : ControllerBase
    {
        IGeneralService<AddTestimonialDto, UpdateTestimonialDto, GetTestimonialDto> _generalService;

        public TestimonialsController(IGeneralService<AddTestimonialDto, UpdateTestimonialDto, GetTestimonialDto> generalService)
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
        public ActionResult Add(AddTestimonialDto addFeatureDto)
        {
            _generalService.Add(addFeatureDto);
            return Ok("Ekleme başarılı!");
        }
        [HttpPut("{id}")]
        public ActionResult Update(UpdateTestimonialDto updateFeatureDto, int id)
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
