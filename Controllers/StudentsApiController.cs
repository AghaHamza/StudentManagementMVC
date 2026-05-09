using Microsoft.AspNetCore.Mvc;
using MyFirstMVC.Data;
using MyFirstMVC.Models;
using Microsoft.EntityFrameworkCore;

namespace MyFirstMVC.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentsApiController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public StudentsApiController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/StudentsApi
        [HttpGet]
        public ActionResult<IEnumerable<Student>> GetStudents()
        {
            var students = _context.Students.ToList();
            return Ok(students);
        }

        // GET: api/StudentsApi/5
        [HttpGet("{id}")]
        public ActionResult<Student> GetStudent(int id)
        {
            var student = _context.Students.Find(id);

            if (student == null)
            {
                return NotFound(new { message = "Student not found" });
            }

            return Ok(student);
        }

        // POST: api/StudentsApi
        [HttpPost]
        public ActionResult<Student> CreateStudent(Student student)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            _context.Students.Add(student);
            _context.SaveChanges();

            return CreatedAtAction(
                nameof(GetStudent), 
                new { id = student.Id }, 
                student
            );
        }

        // PUT: api/StudentsApi/5
        [HttpPut("{id}")]
        public IActionResult UpdateStudent(int id, Student student)
        {
            if (id != student.Id)
            {
                return BadRequest(new { message = "ID mismatch" });
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var existingStudent = _context.Students.Find(id);
            if (existingStudent == null)
            {
                return NotFound(new { message = "Student not found" });
            }

            existingStudent.Name = student.Name;
            existingStudent.Marks = student.Marks;
            existingStudent.City = student.City;

            _context.SaveChanges();

            return Ok(existingStudent);
        }

        // DELETE: api/StudentsApi/5
        [HttpDelete("{id}")]
        public IActionResult DeleteStudent(int id)
        {
            var student = _context.Students.Find(id);
            
            if (student == null)
            {
                return NotFound(new { message = "Student not found" });
            }

            _context.Students.Remove(student);
            _context.SaveChanges();

            return Ok(new { message = $"Student '{student.Name}' deleted successfully" });
        }

        // GET: api/StudentsApi/passed
        [HttpGet("passed")]
        public ActionResult<IEnumerable<Student>> GetPassedStudents()
        {
            var passedStudents = _context.Students
                .Where(s => s.Marks >= 50)
                .ToList();

            return Ok(passedStudents);
        }

        // GET: api/StudentsApi/city/Rawalpindi
        [HttpGet("city/{city}")]
        public ActionResult<IEnumerable<Student>> GetStudentsByCity(string city)
        {
            var students = _context.Students
                .Where(s => s.City == city)
                .ToList();

            if (!students.Any())
            {
                return NotFound(new { message = $"No students found in {city}" });
            }

            return Ok(students);
        }
    }
}