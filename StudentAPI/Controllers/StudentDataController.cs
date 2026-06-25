using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Abstractions;

namespace StudentAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentDataController : ControllerBase
    {
        static List<Student> students = new List<Student>()
        {
            new Student{Id=1, Name="John", Course="C#"},
            new Student{Id=2, Name="David", Course="SQL"}
        };
        [HttpGet]
        public IActionResult GetAll() 
        {
            return Ok(students);
        }
        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var student = students.FirstOrDefault(x => x.Id == id);
            if(student == null) return NotFound();
            return Ok(student);
        }
        [HttpPost]
        public IActionResult UpdateStudent(int id, Student s)
        {
            var student = students.FirstOrDefault(x => x.Id == id);
            if (student == null) return NotFound();
            student.Name = s.Name;
            student.Course = s.Course;
            return Ok(student);
        }
    }
}
