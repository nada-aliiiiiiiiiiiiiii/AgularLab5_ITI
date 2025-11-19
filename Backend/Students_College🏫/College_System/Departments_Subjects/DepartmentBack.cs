namespace College_System.Departments_Subjects
{
    public class DepartmentBack
    {

        public int DepartmentID { get; set; }
        public string Department_name { get; set; } = string.Empty;

        public List<SubjectInfo> Subjects { get; set; } = new List<SubjectInfo>();
    }
}
