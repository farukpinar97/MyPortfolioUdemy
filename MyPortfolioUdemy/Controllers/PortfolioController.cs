using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MyPortfolioUdemy.DAL.Context;
using MyPortfolioUdemy.DAL.Entities;

namespace MyPortfolioUdemy.Controllers
{
    public class PortfolioController : Controller
    {
        MyPortfolioContext portfolioContext = new MyPortfolioContext();
        public IActionResult PortfolioList(int page = 1)
        {
            int pageSize = 9;

            var totalCount = portfolioContext.Portfolios.Count();

            var values = portfolioContext.Portfolios
                .OrderBy(x => x.PortfolioID)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            ViewBag.CurrentPage = page;
            ViewBag.TotalPages = (int)Math.Ceiling((double)totalCount / pageSize);

            return View(values);
        }

        [HttpGet]
        public IActionResult CreatePortfolio()
        {
            return View();
        }

        [HttpPost]
        public IActionResult CreatePortfolio(Portfolio model)
        {
            portfolioContext.Portfolios.Add(model);
            portfolioContext.SaveChanges();
            return RedirectToAction("PortfolioList");
        }

        public IActionResult DeletePortfolio(int id)
        {
            var value = portfolioContext.Portfolios.Find(id);
            portfolioContext.Portfolios.Remove(value);
            portfolioContext.SaveChanges();
            return RedirectToAction("PortfolioList");
        }

        [HttpGet]
        public IActionResult UpdatePortfolio(int id)
        {
            var value = portfolioContext.Portfolios.Find(id);
            return View(value);
        }

        [HttpPost]
        public IActionResult UpdatePortfolio(Portfolio model)
        {
            var value = portfolioContext.Portfolios.Find(model.PortfolioID);

            value.Title = model.Title;
            value.SubTitle = model.SubTitle;
            value.ImageUrl = model.ImageUrl;
            value.Url = model.Url;
            value.Description = model.Description;

            portfolioContext.SaveChanges();
            return RedirectToAction("PortfolioList");
        }
    }
}
