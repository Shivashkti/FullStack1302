using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace ActionFilterinMVC.Controllers
{
    public class NoActionFilterController : Controller
    {
        // GET: NoActionFilter
        public ActionResult Index()
        {
            string hi = Method1();
            return View();
        }

        [NonAction]
        public string Method1()
        {
            return "Hello";
        }
    }
}