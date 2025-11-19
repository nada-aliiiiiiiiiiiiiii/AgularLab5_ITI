using College_System.Models;
using College_System.Students;

namespace College_System.Services
{
    public interface IStudentService
    {
        Task<(List<StudentBack> students, PaginationInfo paginationInfo)> GetAllStudents(int? StudentId = null, string? StudentFirstname = null, string? DepartmentName = null, string? SubjectName = null,int PageNumber =1);
        Task<StudentBack> GetStudentById(int studentId);
        Task<StudentBack> CreateStudent(StudentDTO studentDTO);
        Task<StudentBack> UpdateStudent(int studentId, StudentDTO studentDTO);
        Task<bool> DeleteStudent(int studentId);
    }
}
