using Microsoft.AspNetCore.Mvc;
using MyFirstMVC.Models;
using MyFirstMVC.Data;
using Microsoft.EntityFrameworkCore;

namespace MyFirstMVC.Controllers
{
    public class StudentController : Controller
    {
        private readonly ApplicationDbContext _context;

        // Constructor - Dependency Injection
        public StudentController(ApplicationDbContext context)
        {
            _context = context;
        }

        // ========== READ - List All ==========
        public IActionResult Index()
        {
            var students = _context.Students.ToList();
            return View(students);
        }

        // ========== READ - Single Student ==========
        public IActionResult Details(int id)
        {
            var student = _context.Students.FirstOrDefault(s => s.Id == id);

            if (student == null)
            {
                return NotFound();
            }

            return View(student);
        }

        // ========== CREATE - Show Form ==========
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        // ========== CREATE - Process Form ==========
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Student student)
        {
            if (ModelState.IsValid)
            {
                _context.Students.Add(student);
                _context.SaveChanges();

                TempData["SuccessMessage"] = $"Student '{student.Name}' added successfully!";
                return RedirectToAction("Index");
            }

            return View(student);
        }

        // ========== UPDATE - Show Form ==========
        [HttpGet]
        public IActionResult Edit(int id)
        {
            var student = _context.Students.FirstOrDefault(s => s.Id == id);

            if (student == null)
            {
                return NotFound();
            }

            return View(student);
        }

        // ========== UPDATE - Process Form ==========
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, Student student)
        {
            if (id != student.Id)
            {
                return BadRequest();
            }

            if (ModelState.IsValid)
            {
                _context.Students.Update(student);
                _context.SaveChanges();

                TempData["SuccessMessage"] = $"Student '{student.Name}' updated successfully!";
                return RedirectToAction("Index");
            }

            return View(student);
        }

        // ========== DELETE - Show Confirmation ==========
        [HttpGet]
        public IActionResult Delete(int id)
        {
            var student = _context.Students.FirstOrDefault(s => s.Id == id);

            if (student == null)
            {
                return NotFound();
            }

            return View(student);
        }

        // ========== DELETE - Process ==========
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var student = _context.Students.FirstOrDefault(s => s.Id == id);

            if (student == null)
            {
                return NotFound();
            }

            _context.Students.Remove(student);
            _context.SaveChanges();

            TempData["SuccessMessage"] = $"Student '{student.Name}' deleted successfully!";
            return RedirectToAction("Index");
        }
    }
}