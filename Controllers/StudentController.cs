using Microsoft.AspNetCore.Mvc;
using CRUD_Applications.Models;

namespace CRUD_Applications.Controllers
{
    [ApiController]
    [Route("api/[controller]")]  // Endpoint will be: /api/students
    public class StudentsController : ControllerBase
    {
        // In-memory student list (like temporary database)
        private static List<Student> students = new List<Student>()
        {
            new Student { Id = 1, Name = "Pravesh Mishra", Age = 22, Course = "B.Tech" },
            new Student { Id = 2, Name = "Amit Sharma", Age = 21, Course = "BCA" }
        };

        // GET: api/students
        [HttpGet]
        public ActionResult<IEnumerable<Student>> GetAllStudents()
        {
            return Ok(students);
        }

        // GET: api/students/1
        [HttpGet("{id}")]
        public ActionResult<Student> GetStudentById(int id)
        {
            var student = students.FirstOrDefault(s => s.Id == id);
            if (student == null)
                return NotFound($"Student with Id={id} not found");
            return Ok(student);
        }

        // POST: api/students
        [HttpPost]
        public ActionResult AddStudent([FromBody] Student newStudent)
        {
            newStudent.Id = students.Max(s => s.Id) + 1;
            students.Add(newStudent);
            return CreatedAtAction(nameof(GetStudentById), new { id = newStudent.Id }, newStudent);
        }

        // PUT: api/students/1
        [HttpPut("{id}")]
        public ActionResult UpdateStudent(int id, [FromBody] Student updatedStudent)
        {
            var student = students.FirstOrDefault(s => s.Id == id);
            if (student == null)
                return NotFound($"Student with Id={id} not found");

            student.Name = updatedStudent.Name;
            student.Age = updatedStudent.Age;
            student.Course = updatedStudent.Course;

            return Ok(student);
        }

        // DELETE: api/students/1
        [HttpDelete("{id}")]
        public ActionResult DeleteStudent(int id)
        {
            var student = students.FirstOrDefault(s => s.Id == id);
            if (student == null)
                return NotFound($"Student with Id={id} not found");

            students.Remove(student);
            return Ok($"Student with Id={id} deleted successfully");
        }
    }
}
