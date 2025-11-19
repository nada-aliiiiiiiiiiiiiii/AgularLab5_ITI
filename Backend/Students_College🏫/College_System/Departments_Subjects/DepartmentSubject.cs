using College_System.Subjects;
namespace College_System.Departments_Subjects
{
    public class DepartmentSubject
    {
        // Forign key + Navigation Property 

        public int SubjectID;
        public Subject Subject;

        public int DepartmentID;
        public Department Department;

    }
}
