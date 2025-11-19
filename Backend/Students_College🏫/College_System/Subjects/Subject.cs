using College_System.Departments_Subjects;
using College_System.Students;
using System.ComponentModel.DataAnnotations;

namespace College_System.Subjects
{
    public class Subject
    {
        [Key] public int Id { get; set; }
        [Required] public string Name { get; set; } = string.Empty;

        // Relation many to many (with department)
        public ICollection<DepartmentSubject> DepartmentSubject { get; set; }

        // Relation many to many (with student)

        public ICollection<StudentSubject> StudentSubject { get; set;}
    }

}
