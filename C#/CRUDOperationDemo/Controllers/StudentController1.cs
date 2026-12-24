using CRUDOperationDemo.Models;
using Microsoft.AspNetCore.Mvc;

namespace CRUDOperationDemo.Controllers
{
    public class StudentController : Controller
    {
        private readonly StudentDbContext _db;

        public StudentController(StudentDbContext db)
        {
            _db = db;
        }

        public IActionResult Index()
        {
            List<Student> lst = _db.Students.ToList();
            return View(lst);
        }

        [HttpGet]
        public IActionResult SaveStudent()
        {
            return View();
        }

        [HttpPost]
        public IActionResult SaveStudent(Student s)
        {
            if (ModelState.IsValid)
            {
                _db.Students.Add(s);
                _db.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(s);
        }

        [HttpGet]
        public IActionResult EditStudent(int id)
        {
            Student s = _db.Students.Find(id);
            return View(s);
        }

        [HttpPost]
        public IActionResult EditStudent(Student s)
        {
            if (ModelState.IsValid)
            {
                _db.Students.Update(s);
                _db.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(s);
        }

        [HttpGet]
        public IActionResult DeleteStudent(int id)
        {
            Student s = _db.Students.Find(id);
            if (s != null)
            {
                _db.Students.Remove(s);
                _db.SaveChanges();
            }
            return RedirectToAction("Index");
        }
    }
}
