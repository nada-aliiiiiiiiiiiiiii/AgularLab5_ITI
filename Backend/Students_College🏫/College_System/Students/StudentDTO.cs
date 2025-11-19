namespace College_System.Students
{
    public class StudentDTO
    {
        public string FirstName { get; set; } = string.Empty;


        public string LastName { get; set; } = string.Empty;

        public double GPA { get; set; }

        public int Grade { get; set; }

        public int Department_ID { get; set; }

        public List <int> Subjects_IDs { get; set; }
    }
}
