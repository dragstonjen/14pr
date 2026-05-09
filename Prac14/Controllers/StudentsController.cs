using Microsoft.AspNetCore.Mvc;
using Prac14.Models;

namespace Prac14.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class StudentsController : ControllerBase
    {
        [HttpPost("create")]
        public IActionResult CreateStudent([FromBody] StudentDto student)
        {
            return Ok(new { message = $"Студент {student.Name} успішно створений!", data = student });
        }

        [HttpGet("search")]
        public IActionResult SearchStudent([FromQuery] string name)
        {
            return Ok(new { message = $"Ви шукаєте студента з ім'ям: {name}" });
        }
    }
}