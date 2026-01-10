using Microsoft.AspNetCore.Mvc;
using PartyInviter.Models;

namespace PartyInviter.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public ViewResult RsvpForm()
        {
            return View();
        }

        [HttpPost]
        public ViewResult RsvpForm(GuestResponse guestResponse)
        {
            if (ModelState.IsValid)
            {
                Repository.AddResponse(guestResponse);
                return View("Thanks", guestResponse);
            }
            return View();
        }

        // ✅ NEW ACTION
        public IActionResult Summary()
        {
            return View(Repository.Responses);
        }
    }
}
