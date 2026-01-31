using Microsoft.AspNetCore.Mvc;
using MyPortfolioUdemy.DAL.Context;
using MyPortfolioUdemy.DAL.Entities;

namespace MyPortfolioUdemy.Controllers
{
    public class FeatureController : Controller
    {
        MyPortfolioContext portfolioContext = new MyPortfolioContext();

        public IActionResult Index()
        {
            var feature = portfolioContext.Features.FirstOrDefault();

            if (feature == null)
            {
                feature = new Feature();
                portfolioContext.Features.Add(feature);
                portfolioContext.SaveChanges();
            }

            return View(feature);
        }

        [HttpPost]
        public IActionResult Index(Feature model)
        {
            var feature = portfolioContext.Features.FirstOrDefault();

            if (feature != null)
            {
                feature.Title = model.Title;
                feature.Description = model.Description;

                portfolioContext.SaveChanges();
            }

            return RedirectToAction("Index");
        }
    }
}
