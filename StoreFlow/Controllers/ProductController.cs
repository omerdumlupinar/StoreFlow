using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using StoreFlow.Context;
using StoreFlow.Entities;

namespace StoreFlow.Controllers
{
    public class ProductController : Controller
    {
        private readonly StoreContext _storeContext;

        public ProductController(StoreContext storeContext)
        {
            _storeContext = storeContext;
        }

        [HttpGet]
        public IActionResult ProductList()
        {
            var data = _storeContext.Products.Include(i => i.Category).ToList();
            return View(data);
        }

        [HttpGet]
        public IActionResult CreateProduct()
        {
            var data = _storeContext.Categories.Select(i => new SelectListItem
            {
                Value = i.CategoryId.ToString(),
                Text = i.CategoryName
            }).ToList();
            ViewBag.categoryData = data;
            return View();
        }

        [HttpPost]
        public IActionResult CreateProduct(Product product)
        {
            _storeContext.Add(product);
            _storeContext.SaveChanges();
            return RedirectToAction("ProductList");
        }

        [HttpGet]
        public IActionResult UpdateProduct(int id)
        {
            var idData = _storeContext.Products.Find(id);

            var data = _storeContext.Categories.Select(i => new SelectListItem
            {
                Value = i.CategoryId.ToString(),
                Text = i.CategoryName
            }).ToList();
            ViewBag.categoryData = data;

            return View(idData);
        }

        [HttpPost]
        public IActionResult UpdateProduct(Product product)
        {
            _storeContext.Update(product);
            _storeContext.SaveChanges();
            return RedirectToAction("ProductList");
        }
        public IActionResult DeleteProduct(int id)
        {
            var data = _storeContext.Products.Find(id);
            _storeContext.Remove(data);
            _storeContext.SaveChanges();
            return RedirectToAction("ProductList");
        }
    }
}
