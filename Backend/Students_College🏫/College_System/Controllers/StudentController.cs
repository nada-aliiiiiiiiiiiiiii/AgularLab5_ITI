using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using College_System.Services;
using College_System.Students;
using Microsoft.AspNetCore.Authorization;
using College_System.Models;
using College_System.Subjects;

namespace College_System.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentController : ControllerBase
    {
        private readonly IStudentService _studentService;

        public StudentController(IStudentService studentService)
        {
            _studentService = studentService;
        }

        // 1- Get All Student
        [Authorize(Roles = "Admin")]
        [HttpGet("A_GetAllStudent")]
        public async Task<ActionResult<(List<StudentBack> students, PaginationInfo paginationInfo)>> GetAllStudents(int? StudentId = null, string? StudentFirstname = null, string? DepartmentName = null, string? SubjectName = null, int PageNumber = 1)
        {
            try
            {
                var (students, paginationInfo) = await _studentService.GetAllStudents(StudentId, StudentFirstname, DepartmentName, SubjectName, PageNumber);
                return Ok(new { students, paginationInfo });
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        // 2-Get Student by id
        [Authorize]
        [HttpGet("GetStudentByID")]
        public async Task<ActionResult<StudentBack>> GetStudentById([FromQuery] int id)
        {
            var student = await _studentService.GetStudentById(id);
            if (student == null)
                return NotFound();
            return Ok(student);
        }



        // 3-Create Student
        [Authorize]
        [HttpPost("create Student")]
        public async Task<ActionResult<StudentBack>> CreateStudent([FromBody]StudentDTO studentDTO)
        {
            try
            {
                var createdStudent = await _studentService.CreateStudent(studentDTO);
                return Ok(createdStudent);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        // 4-Update Student by id
        [Authorize]
        [HttpPut("Updata Student By ID")]
        public async Task<ActionResult<StudentBack>> UpdateStudent(int id, [FromBody] StudentDTO studentDTO)
        {
            try
            {
                var updatedStudent = await _studentService.UpdateStudent(id, studentDTO);

                if (updatedStudent == null)
                    return NotFound();

                return Ok(updatedStudent);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        // 5-Delete Student 
        [Authorize(Roles = "Admin")]
        [HttpDelete("A_Delete Student")]
        public async Task<ActionResult<bool>> DeleteStudent(int id)
        {
            var result = await _studentService.DeleteStudent(id);

            if (!result)
                return NotFound();

            return Ok(result);
        }
    }
}

