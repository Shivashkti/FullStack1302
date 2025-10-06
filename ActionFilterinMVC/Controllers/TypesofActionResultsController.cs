using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace ActionFilterinMVC.Controllers
{
    public class Person1
    {
        public int Id { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }

    }
    public class TypesofActionResultsController : Controller
    {
        // GET: TypesofActionResults
        public ActionResult Index()
        {
            return View();
        }

        public ViewResult Index1()
        {
            return View();
        }

        public PartialViewResult Index11()
        {
            return PartialView("Index1");
        }

        // redirect to URL 
        public RedirectResult RedirResult()
        {
            return Redirect("Index1");
        }

        public ActionResult RedAction()
        {
            return RedirectToAction("Index", "NoActionFilter");
        }

        //return file result 
        public FileResult FileAction()
        {
            return File("~/Web.config", "text");
        }

        // content result 

        public ContentResult ContentRes()
        {
            return Content("<script>alert('Welcome To All');</script>");
        }

        public JsonResult JsonRes()
        {
            var persons = new List<Person1>
           {
              new Person1{Id=1, FirstName="Harry", LastName="Potter"},
              new Person1{Id=2, FirstName="James", LastName="Raj"}
           };

            var jsonRes = Json(persons, JsonRequestBehavior.AllowGet);
            // jsonRes.MaxJsonLength = int.MaxValue;

            return jsonRes;
        }
    }
}