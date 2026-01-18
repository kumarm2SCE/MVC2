using Microsoft.AspNetCore.Mvc;
using MVC2.Models;
using System.Runtime.InteropServices;

namespace MVC2.Controllers
{
    public class AddStudentController : Controller
    {
        public IActionResult AddStudent1()
        {
            MAddStudent objstudent = new MAddStudent();
             
            return View(objstudent);
        }
    }
}
