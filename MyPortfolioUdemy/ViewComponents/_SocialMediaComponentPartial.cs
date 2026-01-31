using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MyPortfolioUdemy.DAL.Context;
using Newtonsoft.Json.Linq;

namespace MyPortfolioUdemy.ViewComponents
{

    public class _SocialMediaComponentPartial : ViewComponent
    {
        MyPortfolioContext portfolioContext = new MyPortfolioContext();
        public IViewComponentResult Invoke()
        {
            var values = portfolioContext.SocialMedias
                             .Where(x => x.Status == true)
                             .ToList();

            return View(values);
        }
    }
}
