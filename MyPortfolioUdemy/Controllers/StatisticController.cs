using Microsoft.AspNetCore.Mvc;
using MyPortfolioUdemy.DAL.Context;
using Microsoft.EntityFrameworkCore;

namespace MyPortfolioUdemy.Controllers
{
    public class StatisticController : Controller
    {
        MyPortfolioContext portfolioContext = new MyPortfolioContext();

        public IActionResult Index()
        {
            // Mesaj İstatistikleri
            ViewBag.v1 = portfolioContext.Messages.Count();
            ViewBag.v2 = portfolioContext.Messages.Where(x => x.IsRead == false).Count();
            ViewBag.v3 = portfolioContext.Messages.Where(x => x.IsRead == true).Count();

            // Yetenek İstatistikleri
            ViewBag.v4 = portfolioContext.Skills.Count();
            ViewBag.v5 = portfolioContext.Skills.Where(x => x.Value >= 80).Count(); // Yüksek seviye yetenekler

            // Portfolyo İstatistikleri
            ViewBag.v6 = portfolioContext.Portfolios.Count();

            // Deneyim İstatistikleri
            ViewBag.v7 = portfolioContext.Experiences.Count();

            // Referans İstatistikleri
            ViewBag.v8 = portfolioContext.Testimonials.Count();

            // Sosyal Medya İstatistikleri
            ViewBag.v9 = portfolioContext.SocialMedias.Count();

            // ToDoList İstatistikleri
            ViewBag.v10 = portfolioContext.ToDoLists.Count();
            ViewBag.v11 = portfolioContext.ToDoLists.Where(x => x.Status == true).Count(); // Tamamlanan görevler
            ViewBag.v12 = portfolioContext.ToDoLists.Where(x => x.Status == false).Count(); // Bekleyen görevler

            // Feature İstatistikleri
            ViewBag.v13 = portfolioContext.Features.Count();

            // Contact İstatistikleri
            ViewBag.v14 = portfolioContext.Contacts.Count();

            // Genel İstatistikler
            ViewBag.v15 = portfolioContext.Abouts.Count();

            // Ortalama Skill Value
            var avgSkill = portfolioContext.Skills.Average(x => (double?)x.Value) ?? 0;
            ViewBag.v16 = Math.Round(avgSkill, 0);

            return View();
        }
    }
}