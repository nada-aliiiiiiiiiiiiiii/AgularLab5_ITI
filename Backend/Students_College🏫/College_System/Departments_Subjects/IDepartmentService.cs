using College_System.Models;
using Microsoft.AspNetCore.Mvc;

namespace College_System.Departments_Subjects
{
    public interface IDepartmentService
    {
        Task<(List<DepartmentBack>, PaginationInfo)> GetAllDepartments(int? departmentId = null, string? departmentName = null, string? subjectName = null , int PageNumber=1);
        Task<DepartmentBack> CreateDepartment([FromBody]DepartmentDTO departmentDTO);
        Task<DepartmentBack> UpdateDepartment(int id, [FromBody] DepartmentDTO departmentDTO);
       
        Task<bool> DeleteDepartment(int id);
    }
}
