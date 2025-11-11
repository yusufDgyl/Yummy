using Microsoft.AspNetCore.Mvc;
using Yummy.WebApi.Dtos.Feature;
using Yummy.WebApi.Dtos.Notification;
using Yummy.WebApi.Interfaces;
using Yummy.WebApi.Services;

namespace Yummy.WebApi.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class NotificationsController : Controller
    {
        IGeneralService<AddNotificationDto, UpdateNotificationDto, GetNotificationDto> _generalService;
        IMessageService<GetNotificationDto> _messageService;

        public NotificationsController(IGeneralService<AddNotificationDto, UpdateNotificationDto, GetNotificationDto> generalService, IMessageService<GetNotificationDto> messageService)
        {
            _generalService = generalService;
            _messageService = messageService;
        }

        [HttpGet("GeyById")]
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
        public ActionResult Add(AddNotificationDto addFeatureDto)
        {
            _generalService.Add(addFeatureDto);
            return Ok("Ekleme başarılı!");
        }
        [HttpPut]
        public ActionResult Update(UpdateNotificationDto updateFeatureDto, int id)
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
