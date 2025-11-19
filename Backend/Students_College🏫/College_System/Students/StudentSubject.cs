using College_System.Subjects;

namespace College_System.Students
{
    public class StudentSubject
    {
        public int StudentID {  get; set; }
        public Student Student { get; set; }

        public int SubjectID;
        public Subject Subject { get; set; }


    }
}
