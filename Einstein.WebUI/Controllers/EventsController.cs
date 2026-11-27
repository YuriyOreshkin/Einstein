using Einstein.Domain.Services;
using Einstein.WebUI.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Einstein.WebUI.Controllers
{
    public class EventsController : Controller
    {
       
        // GET: Events
        [Authorize(Roles = "1")]
        public ActionResult Index()
        {
            return View();
        }

        // GET: Notification
        public ActionResult Editor(CategoryViewModel category)
        {
            return PartialView(category);
        }

    }
}