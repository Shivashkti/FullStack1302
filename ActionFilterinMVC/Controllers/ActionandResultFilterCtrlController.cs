using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace ActionFilterinMVC.Controllers
{
    public class ActionFilterDemo : FilterAttribute, IActionFilter
    {
        public void OnActionExecuted(ActionExecutedContext filterContext)
        {
            //throw new NotImplementedException();
        }

        public void OnActionExecuting(ActionExecutingContext filterContext)
        {
            //throw new NotImplementedException();
        }
    }

    public class ResultFilterDemo : FilterAttribute, IResultFilter
    {
        public void OnResultExecuted(ResultExecutedContext filterContext)
        {
            //throw new NotImplementedException();
        }

        public void OnResultExecuting(ResultExecutingContext filterContext)
        {
            //throw new NotImplementedException();
        }
    }

    public class ActionFilterAttributeDemo : ActionFilterAttribute
    {
        public override void OnActionExecuted(ActionExecutedContext filterContext)
        {
            // base.OnActionExecuted(filterContext);
        }
        public override void OnResultExecuted(ResultExecutedContext filterContext)
        {
            // base.OnResultExecuted(filterContext);
        }
    }

    public class ActionandResultFilterCtrlController : Controller
    {
        //[OutputCache(Duration =10)]
        //[ActionFilterDemo]
        //[ResultFilterDemo]
        [ActionFilterAttributeDemo]
        public ActionResult Index()
        {
            return View();
        }
    }
}