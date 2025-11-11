using Microsoft.AspNetCore.Mvc;

namespace Yummy.WebUI.ViewComponents._MenuDefaultComponents
{
    public class _MenuDefaultComponentPartial : ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View();
        }
    }
}
