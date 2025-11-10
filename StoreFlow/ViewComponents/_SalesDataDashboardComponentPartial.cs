using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StoreFlow.Context;

namespace StoreFlow.ViewComponents
{
    public class _SalesDataDashboardComponentPartial : ViewComponent
    {
        private readonly StoreContext _storeContext;
        public _SalesDataDashboardComponentPartial(StoreContext storeContext)
        {
            _storeContext = storeContext;
        }

        public IViewComponentResult Invoke()
        {
            var data = _storeContext.Orders
                .Include(i=>i.Customer)
                .Include(i=>i.Product)
                .OrderByDescending(i=>i.OrderId)
                .Take(15)
                .ToList();

            return View(data);
        }
    }
}
