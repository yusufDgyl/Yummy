using Microsoft.AspNetCore.Mvc;

namespace Yummy.WebUI.ViewComponents._AdminLayoutDefaultComponents
{
    public class _AdminLayoutHeadDefaultComponentPartial : ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View();
        }
    }
}
