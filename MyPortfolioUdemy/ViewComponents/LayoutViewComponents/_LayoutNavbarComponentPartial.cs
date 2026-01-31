using Microsoft.AspNetCore.Mvc;
using MyPortfolioUdemy.DAL.Context;

namespace MyPortfolioUdemy.ViewComponents.LayoutViewComponents
{
    public class _LayoutNavbarComponentPartial:ViewComponent
    {
        MyPortfolioContext portfolioContext = new MyPortfolioContext();
        public IViewComponentResult Invoke()
        {
            ViewBag.ToDoListCount = portfolioContext.ToDoLists.Where(x => x.Status == false).Count();
            var values = portfolioContext.ToDoLists.Where(x => x.Status == false).ToList();
            return View(values);
        }
    }
}
