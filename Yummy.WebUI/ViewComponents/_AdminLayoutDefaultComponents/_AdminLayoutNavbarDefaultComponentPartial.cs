using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using Yummy.WebUI.Dtos.Message;

namespace Yummy.WebUI.ViewComponents._AdminLayoutDefaultComponents
{
    public class _AdminLayoutNavbarDefaultComponentPartial : ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View();
        }
    }
}
