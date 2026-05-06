using Microsoft.AspNetCore.Mvc;
using CourseRegistrationApp.Models;

namespace CourseRegistrationApp.Controllers
{
    public class StudentController : Controller
    {
        // GET METHOD
        public IActionResult Register()
        {
            return View(); // we will create view here and hence returning
        }

        // For two way data binding
        [HttpPost]
        public IActionResult Register(Student model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            ViewBag.Message = "Registration successful...!!";
            return View();
        }

        public IActionResult Index()
        {
            return View();
        }
    }
}