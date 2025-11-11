using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Yummy.WebApi.Dtos.About;
using Yummy.WebApi.Interfaces;

namespace Yummy.WebApi.Controllers
{
	[Route("api/[controller]")]
	[ApiController]
	public class AboutsController : ControllerBase
	{
		IGeneralService<AddAboutDto, UpdateAboutDto, GetAboutDto> _generalService;

		public AboutsController(IGeneralService<AddAboutDto, UpdateAboutDto, GetAboutDto> generalService)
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
		public ActionResult Add(AddAboutDto addAboutDto)
		{
			_generalService.Add(addAboutDto);
			return Ok("Ekleme başarılı!");
		}
		[HttpPut("{id}")]
		public ActionResult Update(UpdateAboutDto updateAboutDto, int id)
		{
			_generalService.Update(updateAboutDto, id);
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
