using Microsoft.AspNetCore.Mvc;

namespace WebApplication1.Controllers
{
    public class secondController : Controller
    {
        public IActionResult welcome()
        {
            ViewBag.Name = "Bishesh";
            ViewBag.StudentId = "10";
            ViewBag.Subject = "Net centric compute";
            return View();
        }
        public ActionResult MultiStatement()
        {
            return View();
        }
        public ActionResult IfStatement()
        {
            return View();
        }
    }

}
