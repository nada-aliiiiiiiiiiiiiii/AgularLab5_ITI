using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using College_System.Departments_Subjects;
using Microsoft.AspNetCore.Authorization;
using College_System.Models;

namespace College_System.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DepartmentController : ControllerBase
    {
        private readonly IDepartmentService _departmentService;

        public DepartmentController(IDepartmentService departmentService)
        {
            _departmentService = departmentService;
        }

        //1-
       // [Authorize]
        [HttpGet("Get All Departments")]
        public async Task<ActionResult<(List<DepartmentBack>, PaginationInfo)>> GetAllDepartments(int? departmentId = null, string? departmentName = null, string? subjectName = null , int PageNumber =1)
        {
            var (departments,PaginationInfo) = await _departmentService.GetAllDepartments(departmentId, departmentName, subjectName,PageNumber);
            return Ok(new { departments, PaginationInfo });
        }

        //2-
        //[Authorize(Roles ="Admin")]
        [HttpPost("A_Create New  Department")]
        public async Task<IActionResult> CreateDepartment([FromBody] DepartmentDTO departmentDTO)
        {
            var addedDepartment = await _departmentService.CreateDepartment(departmentDTO);
            return CreatedAtAction(nameof(GetAllDepartments), addedDepartment);
        }


        //3-
       // [Authorize(Roles = "Admin")]
        [HttpPut("A_Update Department")]
        public async Task<IActionResult> UpdateDepartment(int id, [FromBody] DepartmentDTO departmentDTO)
        {
            var updatedDepartment = await _departmentService.UpdateDepartment(id, departmentDTO);
            return Ok(updatedDepartment);
        }

       

        //4-
        //[Authorize(Roles = "Admin")]
        [HttpDelete("A_Remove Department")]
        public async Task<IActionResult> RemoveDepartment(int id)
        {
            var isDeleted = await _departmentService.DeleteDepartment(id);

            if (isDeleted)
            {
                return NoContent(); // Return 204 No Content for successful deletion
            }
            else
            {
                return NotFound(); // Return 404 Not Found if department with the given id is not found
            }
        }
    }
}
