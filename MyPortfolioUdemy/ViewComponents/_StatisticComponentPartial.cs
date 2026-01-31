using Microsoft.AspNetCore.Mvc;
using MyPortfolioUdemy.DAL.Context;

namespace MyPortfolioUdemy.ViewComponents
{
    public class _StatisticComponentPartial:ViewComponent
    {
        MyPortfolioContext context = new MyPortfolioContext();

        public IViewComponentResult Invoke()
        {
            ViewBag.SkillCount = context.Skills.Count();
            ViewBag.ProjectCount = context.Portfolios.Count();
            ViewBag.MessageCount = context.Messages.Count();
            ViewBag.TestimonialCount = context.Testimonials.Count();

            return View();
        }
    }
}
