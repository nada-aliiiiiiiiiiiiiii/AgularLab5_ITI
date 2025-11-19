using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using College_System.Subjects;
using Microsoft.AspNetCore.Authorization;
using College_System.Models;

namespace College_System.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SubjectController : ControllerBase
    {
        private readonly ISubjectService _subjectsService;
       
        public SubjectController(ISubjectService subjectsService)
        {
            _subjectsService = subjectsService;
           
        }


        //1-Get all 
        [Authorize]
        [HttpGet("Get All Subject")]
        public async Task<ActionResult<(List<SubjectBack>, PaginationInfo)>> GetAllSubjects(int? SubjectId = null, string? SubjectName = null, int PageNumber = 1)
        {
            try
            {
                var (subjects, paginationInfo) = await _subjectsService.GetAllSubjects(SubjectId, SubjectName, PageNumber);
                return Ok(new { subjects, paginationInfo });
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }


        //2-Create new Subject
        [Authorize(Roles = "Admin")]
        [HttpPost("A_Add New Subject")]
        public async Task<IActionResult> CreateSubject([FromBody] SubjectDTO subjectDTO)
        {
            try
            {
                var subjects = await _subjectsService.CreateSubject(subjectDTO);
                return Ok(subjects);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }

        }

        //3- Update by Id 
        [Authorize(Roles = "Admin")]
        [HttpPut("A_UPDate Subject")]
        public async Task<IActionResult> UpdateSubject(int id, [FromBody] SubjectDTO subjectDTO)
        {

            try
            {
                var subjects = await _subjectsService.UpdateSubject(id, subjectDTO);
                return Ok(subjects);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        //4-Delete By ID
        [Authorize(Roles = "Admin")]
        [HttpDelete("A_delete Subject By ID")]
        public async Task<IActionResult> DeleteSubject(int id)
        {
            try
            {
                var deleted = await _subjectsService.DeleteSubject(id);

                if (deleted)
                {
                    return Ok("Subject deleted successfully.");
                }
                else
                {
                    return NotFound("Subject not found.");
                }
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
