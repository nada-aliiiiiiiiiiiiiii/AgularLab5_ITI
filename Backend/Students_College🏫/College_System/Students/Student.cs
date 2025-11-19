using College_System.Departments_Subjects;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace College_System.Students
{
    public class Student
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string FirstName { get; set; } = string.Empty;

        [Required]
        public string LastName { get; set; } = string.Empty;

        [Range(1, 4)]
        public int Grade { get; set; }


        [Range(0.0, 4.0)]
        public double GPA { get; set; }


        // Relation one to many (with Department)
        [ForeignKey("Department")]
        public int DepartmentID { get; set; }
        public Department Department { get; set; }

        // Relation many to many (with subject)
        public ICollection <StudentSubject> StudentSubject {  get; set; }

    }
}
