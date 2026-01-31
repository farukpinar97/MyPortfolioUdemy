using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MyPortfolioUdemy.DAL.Context;
using System.Linq;

namespace MyPortfolioUdemy.Controllers
{
    public class DashboardController : Controller
    {
        MyPortfolioContext portfolioContext = new MyPortfolioContext();

        public IActionResult Index()
        {
            // Üst İstatistik Kartları
            ViewBag.totalProjects = portfolioContext.Portfolios.Count();
            ViewBag.totalMessages = portfolioContext.Messages.Count();
            ViewBag.unreadMessages = portfolioContext.Messages.Where(x => x.IsRead == false).Count();
            ViewBag.totalSkills = portfolioContext.Skills.Count();

            // Hakkımda Bilgisi
            ViewBag.aboutInfo = portfolioContext.Abouts.FirstOrDefault();

            // Son Eklenen Projeler (Son 5)
            ViewBag.recentProjects = portfolioContext.Portfolios
                .OrderByDescending(x => x.PortfolioID)
                .Take(5)
                .ToList();

            // Son Gelen Mesajlar (Son 5)
            ViewBag.recentMessages = portfolioContext.Messages
                .OrderByDescending(x => x.MessageID)
                .Take(5)
                .ToList();

            // Referanslar (Son 3)
            ViewBag.testimonials = portfolioContext.Testimonials
                .OrderByDescending(x => x.TestimonialID)
                .Take(3)
                .ToList();

            // Yapılacaklar Listesi (İlk 5)
            ViewBag.todoList = portfolioContext.ToDoLists
                .OrderByDescending(x => x.ToDoListID)
                .Take(5)
                .ToList();

            // Grafik verileri için
            ViewBag.experienceCount = portfolioContext.Experiences.Count();
            ViewBag.testimonialCount = portfolioContext.Testimonials.Count();

            return View();
        }
    }
}