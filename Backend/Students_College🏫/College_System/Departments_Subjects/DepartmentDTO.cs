using System.ComponentModel.DataAnnotations;

namespace College_System.Departments_Subjects
{
    public class DepartmentDTO
    {
        [Required]
        public string Department_name { get; set; } = string.Empty;

        [Required]
        public List<int> Subjects_IDs { get; set; }
    }
}
