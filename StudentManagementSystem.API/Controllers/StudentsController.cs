using Microsoft.AspNetCore.Mvc;
using StudentManagementSystem.API.DTOs;
using StudentManagementSystem.API.Models;
using StudentManagementSystem.API.Repositories;

namespace StudentManagementSystem.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentsController : ControllerBase
    {
        private readonly IStudentRepository _studentRepository;
        private readonly ILogger<StudentsController> _logger;

        public StudentsController(IStudentRepository studentRepository, ILogger<StudentsController> logger)
        {
            _studentRepository = studentRepository;
            _logger = logger;
        }

        // GET: api/students
        [HttpGet]
        public async Task<ActionResult<ApiResponse<IEnumerable<Student>>>> GetStudents()
        {
            try
            {
                var students = await _studentRepository.GetAllStudentsAsync();
                return Ok(new ApiResponse<IEnumerable<Student>>
                {
                    Success = true,
                    Message = "Students retrieved successfully",
                    Data = students
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while fetching students");
                return StatusCode(500, new ApiResponse<IEnumerable<Student>>
                {
                    Success = false,
                    Message = "An error occurred while fetching students",
                    Errors = new List<string> { ex.Message }
                });
            }
        }

        // GET: api/students/5
        [HttpGet("{id}")]
        public async Task<ActionResult<ApiResponse<Student>>> GetStudent(int id)
        {
            try
            {
                var student = await _studentRepository.GetStudentByIdAsync(id);
                if (student == null)
                {
                    return NotFound(new ApiResponse<Student>
                    {
                        Success = false,
                        Message = "Student not found"
                    });
                }

                return Ok(new ApiResponse<Student>
                {
                    Success = true,
                    Message = "Student retrieved successfully",
                    Data = student
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while fetching student with ID {Id}", id);
                return StatusCode(500, new ApiResponse<Student>
                {
                    Success = false,
                    Message = "An error occurred while fetching the student",
                    Errors = new List<string> { ex.Message }
                });
            }
        }

        // POST: api/students
        [HttpPost]
        public async Task<ActionResult<ApiResponse<Student>>> PostStudent(StudentCreateDto studentDto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    var errors = ModelState.Values
                        .SelectMany(v => v.Errors)
                        .Select(e => e.ErrorMessage)
                        .ToList();

                    return BadRequest(new ApiResponse<Student>
                    {
                        Success = false,
                        Message = "Validation failed",
                        Errors = errors
                    });
                }

                var student = new Student
                {
                    Name = studentDto.Name,
                    Age = studentDto.Age,
                    Grade = studentDto.Grade,
                    Email = studentDto.Email
                };

                var studentId = await _studentRepository.CreateStudentAsync(student);
                var createdStudent = await _studentRepository.GetStudentByIdAsync(studentId);

                return CreatedAtAction(nameof(GetStudent), new { id = studentId }, new ApiResponse<Student>
                {
                    Success = true,
                    Message = "Student created successfully",
                    Data = createdStudent
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while creating student");
                return StatusCode(500, new ApiResponse<Student>
                {
                    Success = false,
                    Message = "An error occurred while creating the student",
                    Errors = new List<string> { ex.Message }
                });
            }
        }

        // PUT: api/students/5
        [HttpPut("{id}")]
        public async Task<ActionResult<ApiResponse<Student>>> PutStudent(int id, StudentUpdateDto studentDto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    var errors = ModelState.Values
                        .SelectMany(v => v.Errors)
                        .Select(e => e.ErrorMessage)
                        .ToList();

                    return BadRequest(new ApiResponse<Student>
                    {
                        Success = false,
                        Message = "Validation failed",
                        Errors = errors
                    });
                }

                var existingStudent = await _studentRepository.GetStudentByIdAsync(id);
                if (existingStudent == null)
                {
                    return NotFound(new ApiResponse<Student>
                    {
                        Success = false,
                        Message = "Student not found"
                    });
                }

                var student = new Student
                {
                    Name = studentDto.Name,
                    Age = studentDto.Age,
                    Grade = studentDto.Grade,
                    Email = studentDto.Email
                };

                var success = await _studentRepository.UpdateStudentAsync(id, student);
                if (!success)
                {
                    return StatusCode(500, new ApiResponse<Student>
                    {
                        Success = false,
                        Message = "Failed to update student"
                    });
                }

                var updatedStudent = await _studentRepository.GetStudentByIdAsync(id);
                return Ok(new ApiResponse<Student>
                {
                    Success = true,
                    Message = "Student updated successfully",
                    Data = updatedStudent
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while updating student with ID {Id}", id);
                return StatusCode(500, new ApiResponse<Student>
                {
                    Success = false,
                    Message = "An error occurred while updating the student",
                    Errors = new List<string> { ex.Message }
                });
            }
        }

        // DELETE: api/students/5
        [HttpDelete("{id}")]
        public async Task<ActionResult<ApiResponse<object>>> DeleteStudent(int id)
        {
            try
            {
                var student = await _studentRepository.GetStudentByIdAsync(id);
                if (student == null)
                {
                    return NotFound(new ApiResponse<object>
                    {
                        Success = false,
                        Message = "Student not found"
                    });
                }

                var success = await _studentRepository.DeleteStudentAsync(id);
                if (!success)
                {
                    return StatusCode(500, new ApiResponse<object>
                    {
                        Success = false,
                        Message = "Failed to delete student"
                    });
                }

                return Ok(new ApiResponse<object>
                {
                    Success = true,
                    Message = "Student deleted successfully"
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while deleting student with ID {Id}", id);
                return StatusCode(500, new ApiResponse<object>
                {
                    Success = false,
                    Message = "An error occurred while deleting the student",
                    Errors = new List<string> { ex.Message }
                });
            }
            

        }
    }
}