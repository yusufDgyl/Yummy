using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Yummy.WebApi.Dtos.Contact;
using Yummy.WebApi.Interfaces;

namespace Yummy.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ContactsController : ControllerBase
    {
        IGeneralService<AddContactDto, UpdateContactDto, GetContactDto> _ContactService;
        public ContactsController(IGeneralService<AddContactDto, UpdateContactDto, GetContactDto> ContactService)
        {
            _ContactService = ContactService;
        }
        [HttpGet("GetById")]
        public ActionResult GetById(int id)
        {
            return Ok(_ContactService.GetById(id));
        }
        [HttpGet]
        public ActionResult GetAll()
        {
            return Ok(_ContactService.GetAll());
        }
        [HttpPost]
        public ActionResult Add(AddContactDto addContactDto)
        {
            _ContactService.Add(addContactDto);
            return Ok("Ekleme başarılı!");
        }
        [HttpPut("{id}")]
        public ActionResult Update(UpdateContactDto updateContactDto, int id)
        {
            _ContactService.Update(updateContactDto, id);
            return Ok("Güncelleme başarılı!");
        }
        [HttpDelete]
        public ActionResult Delete(int id)
        {
            _ContactService.Delete(id);
            return Ok("Silme başarılı");
        }
    }
}
