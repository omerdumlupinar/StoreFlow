using Microsoft.AspNetCore.Mvc;
using StoreFlow.Context;

namespace StoreFlow.ViewComponents.StatisticsViewComponents
{
    public class _StatisticsWidgetComponentsPartial : ViewComponent
    {
        private readonly StoreContext _storeContext;
        public _StatisticsWidgetComponentsPartial(StoreContext storeContext)
        {
            _storeContext = storeContext;
        }

        public IViewComponentResult Invoke()
        {
            ViewBag.categoryCount = _storeContext.Categories.Count();
            ViewBag.productMaxPrice = _storeContext.Products.Max(i => i.ProductPrice);
            ViewBag.productMaxName = _storeContext.Products.Where(i => i.ProductPrice == _storeContext.Products.Max(i => i.ProductPrice)).Select(i => i.ProductName).FirstOrDefault();
            ViewBag.productMinPrice = _storeContext.Products.Min(i => i.ProductPrice);
            ViewBag.productMinName = _storeContext.Products.Where(i => i.ProductPrice == _storeContext.Products.Min(i => i.ProductPrice)).Select(i => i.ProductName).FirstOrDefault();
            ViewBag.totalSumProdutCaount = _storeContext.Products.Sum(i => i.ProductStock);
            ViewBag.averageProductStock = (int)Math.Floor(_storeContext.Products.Average(i => i.ProductStock));
            ViewBag.averageProductPrice = Math.Round(_storeContext.Products.Average(i => i.ProductPrice), 2);

            ViewBag.biggerPriceThen1000ProductCount = _storeContext.Products.Where(i => i.ProductPrice >= 1000).Count();

            ViewBag.getIds4ProductName = _storeContext.Products.Where(i => i.ProductId == 4).Select(i => i.ProductName).FirstOrDefault();

            ViewBag.stockCountBigger50And100ProductCount = _storeContext.Products.Where(i => i.ProductStock >= 50 && i.ProductStock <= 100).Count();
            return View();
        }
    }
}
