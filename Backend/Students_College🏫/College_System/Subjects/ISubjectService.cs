using College_System.Models;
using Microsoft.AspNetCore.Mvc;

namespace College_System.Subjects
{
    public interface ISubjectService
    {
        Task<(List<SubjectBack> subjects, PaginationInfo paginationInfo)> GetAllSubjects(int? SubjectId = null, string? SubjectName = null, int PageNumber = 1);

        

        Task<SubjectBack> CreateSubject([FromBody] SubjectDTO subjectsDTO);

        Task<SubjectBack> UpdateSubject(int id, [FromBody] SubjectDTO subjectsDTO);

        Task<bool> DeleteSubject(int id);
    }
}
