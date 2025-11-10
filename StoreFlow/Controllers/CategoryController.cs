using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StoreFlow.Context;
using StoreFlow.Entities;

namespace StoreFlow.Controllers
{
    public class CategoryController : Controller
    {
        private readonly StoreContext _storeContext;

        public CategoryController(StoreContext storeContext)
        {
            _storeContext = storeContext;
        }

        public IActionResult CategoryList()
        {
            var data = _storeContext.Categories.ToList();
            return View(data);
        }

        [HttpGet]
        public IActionResult CreateCategory()
        {
            return View();
        }

        [HttpPost]
        public IActionResult CreateCategory(Category category)
        {
            _storeContext.Add(category);
            _storeContext.SaveChanges();
            return RedirectToAction("CategoryList");
        }

        public IActionResult DeleteCategory(int id)
        {
            var data = _storeContext.Categories.Find(id);
            _storeContext.Categories.Remove(data);
            _storeContext.SaveChanges();
            return RedirectToAction("CategoryList");
        }

        [HttpGet]
        public IActionResult UpdateCategory(int id)
        {
            var data = _storeContext.Categories.Find(id);
            return View(data);
        }

        [HttpPost]
        public IActionResult UpdateCategory(Category category)
        {
            _storeContext.Categories.Update(category);
            _storeContext.SaveChanges();
            return RedirectToAction("CategoryList");
        }
    }
}
