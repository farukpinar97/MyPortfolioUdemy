using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MyPortfolioUdemy.DAL.Context;
using MyPortfolioUdemy.DAL.Entities;

namespace MyPortfolioUdemy.Controllers
{
    public class ContactController : Controller
    {
        MyPortfolioContext portfolioContext = new MyPortfolioContext();
        public IActionResult Index()
        {
            var contact = portfolioContext.Contacts.FirstOrDefault();

            if (contact == null)
            {
                contact = new Contact();
                portfolioContext.Contacts.Add(contact);
                portfolioContext.SaveChanges();
            }

            return View(contact);
        }

        [HttpPost]
        public IActionResult Index(Contact model)
        {
            var contact = portfolioContext.Contacts.FirstOrDefault();

            if (contact != null)
            {
                contact.Title = model.Title;
                contact.Description = model.Description;
                contact.Phone1 = model.Phone1;
                contact.Phone2 = model.Phone2;
                contact.Email1 = model.Email1;
                contact.Email2 = model.Email2;
                contact.Address = model.Address;

                portfolioContext.SaveChanges();
            }

            return RedirectToAction("Index");
        }
    }
}
