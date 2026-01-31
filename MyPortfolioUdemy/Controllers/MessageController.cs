using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MyPortfolioUdemy.DAL.Context;
using MyPortfolioUdemy.DAL.Entities;

namespace MyPortfolioUdemy.Controllers
{
    public class MessageController : Controller
    {
        MyPortfolioContext portfolioContext = new MyPortfolioContext();
        //public IActionResult Inbox()
        //{

        //    var values = portfolioContext.Messages.ToList();
        //    return View(values);
        //}
        public IActionResult Inbox(int page = 1)
        {
            int pageSize = 10; // sayfada kaç mesaj gösterilecek

            var totalMessages = portfolioContext.Messages.Count();

            var messages = portfolioContext.Messages
                .OrderByDescending(x => x.SendDate)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            ViewBag.CurrentPage = page;
            ViewBag.TotalPages = (int)Math.Ceiling((double)totalMessages / pageSize);

            return View(messages);
        }


        public IActionResult ChangeIsReadToTrue(int id)
        {
            var value = portfolioContext.Messages.Find(id);
            value.IsRead = true;
            portfolioContext.SaveChanges();
            return RedirectToAction("Inbox");
        }

        public IActionResult ChangeIsReadToFalse(int id)
        {
            var value = portfolioContext.Messages.Find(id);
            value.IsRead = false;
            portfolioContext.SaveChanges();
            return RedirectToAction("Inbox");
        }

        public ActionResult DeleteMessage(int id) 
        {
            var value = portfolioContext.Messages.Find(id);
            portfolioContext.Messages.Remove(value);
            portfolioContext.SaveChanges();
            return RedirectToAction("Inbox");
        }

        public IActionResult MessageDetail(int id)
        {
            var value = portfolioContext.Messages.Find(id);
            return View(value);
        }

        [HttpPost]
        public IActionResult SendMessage(Message model)
        {
            model.SendDate = DateTime.Now; // mesaj gönderim tarihi
            model.IsRead = false; // varsayılan okunmadı

            portfolioContext.Messages.Add(model);
            portfolioContext.SaveChanges();

            return Ok("OK"); // Redirect yok
        }

    }
}
