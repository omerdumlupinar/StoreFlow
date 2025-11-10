using Microsoft.AspNetCore.Mvc;

namespace StoreFlow.ViewComponents
{
    public class _LeftSidebarDashboardComponentPartial:ViewComponent
    {
        public IViewComponentResult Invoke() {  return View(); }
    }
}
