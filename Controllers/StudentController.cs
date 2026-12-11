
using Microsoft.AspNetCore.Mvc;
using StudentAPILogging.Models;

namespace StudentAPILogging.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentsController : ControllerBase
    {
        private readonly ILogger<StudentsController> _logger;

        private static readonly List<Student> students = new()
        {
            new Student { Id = 1, Name = "Arun", Department = "CSE" },
            new Student { Id = 2, Name = "Priya", Department = "IT" },
            new Student { Id = 3, Name = "Karthik", Department = "ECE" }
        };

        public StudentsController(ILogger<StudentsController> logger)
        {
            _logger = logger;
        }

        [HttpGet("{id}")]
        public IActionResult GetStudentById(int id)
        {
            try
            {
                var student = students.FirstOrDefault(s => s.Id == id);

                if (student == null)
                {
                    _logger.LogWarning(
                        "Student {StudentId} was not found", id);

                    return NotFound("Student not found");
                }

                _logger.LogInformation(
                    "Student {StudentId} retrieved successfully", id);

                return Ok(student);
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Unexpected error while retrieving student {StudentId}", id);

                return StatusCode(500, "An unexpected error occurred.");
            }
        }

        // Testing endpoint to verify error logging
        [HttpGet("test-error")]
        public IActionResult TestError()
        {
            try
            {
                throw new InvalidOperationException("Test exception");
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "An unexpected error occurred in the Student API");

                return StatusCode(500, "An unexpected error occurred.");
            }
        }
    }
}
