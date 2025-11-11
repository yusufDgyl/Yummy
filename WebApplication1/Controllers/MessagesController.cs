using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR.Protocol;
using Yummy.WebApi.Dtos.Message;
using Yummy.WebApi.Dtos.Testimonial;
using Yummy.WebApi.Interfaces;
using Yummy.WebApi.Services;

namespace Yummy.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MessagesController : ControllerBase
    {
        IGeneralService<AddMessageDto, UpdateMessageDto, GetMessageDto> _generalService;
        IMessageService<GetMessageDto> _messageService;

        public MessagesController(IGeneralService<AddMessageDto, UpdateMessageDto, GetMessageDto> generalService, IMessageService<GetMessageDto> messageService)
        {
            _generalService = generalService;
            _messageService = messageService;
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
        public ActionResult Add(AddMessageDto addFeatureDto)
        {
            _generalService.Add(addFeatureDto);
            return Ok("Ekleme başarılı!");
        }
        [HttpPut("{id}")]
        public ActionResult Update(UpdateMessageDto updateFeatureDto, int id)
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
        [HttpGet("GetMessageByUnread")]
        public IActionResult GetMessageByUnread()
        {
            var unreadenMessages = _messageService.GetAllUnreadMessage();
            return Ok(unreadenMessages);
        }
    }
}
