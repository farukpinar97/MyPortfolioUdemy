using Microsoft.AspNetCore.Mvc;
using MyPortfolioUdemy.DAL.Context;
using MyPortfolioUdemy.DAL.Entities;

namespace MyPortfolioUdemy.Controllers
{
    public class AboutController : Controller
    {
        MyPortfolioContext portfolioContext = new MyPortfolioContext();

        public IActionResult Index()
        {
            var about = portfolioContext.Abouts.FirstOrDefault();

            if (about == null)
            {
                about = new About();
                portfolioContext.Abouts.Add(about);
                portfolioContext.SaveChanges();
            }

            return View(about);
        }

        [HttpPost]
        public IActionResult Index(About model)
        {
            var about = portfolioContext.Abouts.FirstOrDefault();

            if (about != null)
            {
                about.Title = model.Title;
                about.SubDescription = model.SubDescription;
                about.Details = model.Details;

                portfolioContext.SaveChanges();
            }

            return RedirectToAction("Index");
        }
    }
}
