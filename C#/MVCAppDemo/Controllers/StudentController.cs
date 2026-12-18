using Microsoft.AspNetCore.Mvc;
using MVCAppDemo.Models;

namespace MVCAppDemo.Controllers
{
    public class StudentController : Controller
    {
        public IActionResult RazorPractice()
        {
            //Student Object
            Student student = new Student();
            //Assign Student Details
            student.Id = 1;
            student.Name = "Puja";
            student.Email = "pujakurde@gmail.com";
            student.Age = 22;
            student.Marks = 85;
            return View(student);

        }
        public IActionResult Index()
        {
            return View();
        }
        
    }
}
