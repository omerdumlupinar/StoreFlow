using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StoreFlow.Context;
using System.Threading.Tasks;

namespace StoreFlow.ViewComponents
{
    public class _CardStatisticsDashboardComponentPartial : ViewComponent
    {
        private readonly StoreContext _storeContext;

        public _CardStatisticsDashboardComponentPartial(StoreContext storeContext)
        {
            _storeContext = storeContext;
        }

        public IViewComponentResult Invoke()
        {
            ViewBag.totalCustomerCount = _storeContext.Customers.Count();
            ViewBag.totalCategoryCount = _storeContext.Categories.Count();
            ViewBag.totalProductCount = _storeContext.Products.Count();
            ViewBag.avgCustomerBalance = Math.Round(_storeContext.Customers.Average(x => x.CustomerBalance),2);
            ViewBag.totalOrderCount = _storeContext.Orders.Count();
            ViewBag.sumOrderProductCount = _storeContext.Orders.Sum(x => x.OrderCount);
            return View();
        }
    }
}
