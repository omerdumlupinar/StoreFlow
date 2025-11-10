using Microsoft.AspNetCore.Mvc;
using StoreFlow.Context;

namespace StoreFlow.ViewComponents
{
    public class _TodoDashboardComponentPartial:ViewComponent
    {
        private readonly StoreContext _storeContext;

        public _TodoDashboardComponentPartial(StoreContext storeContext)
        {
            _storeContext = storeContext;
        }

        public IViewComponentResult Invoke() 
        {  
            var data= _storeContext.Todos.Take(10).ToList();
            return View(data);
        }
    }
}
