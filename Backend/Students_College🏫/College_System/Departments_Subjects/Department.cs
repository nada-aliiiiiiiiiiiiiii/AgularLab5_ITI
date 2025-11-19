using College_System.Students;
using System.ComponentModel.DataAnnotations;

namespace College_System.Departments_Subjects
{
    public class Department
    {
        [Key]
        public int Id { get; set; }

        public string Department_name { get; set; }=string.Empty;

        // Relation many to many (with subject)
        public ICollection<DepartmentSubject> DepartmentSubject { get; set; }

        // Relation many to one (with student)
        public ICollection<Student> Students { get; set; }

    }
}
