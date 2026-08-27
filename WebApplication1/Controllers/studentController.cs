using Microsoft.AspNetCore.Mvc;
using WebApplication1.Models;

namespace WebApplication1.Controllers
{
    public class studentController : Controller
    {
        public IActionResult Index()
        {
            student std = new student();
            std.id = 1;
            std.name = "John Doe";
            std.age = 20;
            return View(std);
            
        }
    }
}
