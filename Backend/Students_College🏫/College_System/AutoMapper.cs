using AutoMapper;
using College_System.Departments_Subjects;
using College_System.Students;
using College_System.Subjects;

namespace Students_System
{
    public class AutoMapper :Profile
    {
        public AutoMapper() 
        {
            //1-Subject
            CreateMap<Subject, SubjectDTO>();
            CreateMap<SubjectDTO, Subject>();

            CreateMap<Subject, SubjectBack>();
            CreateMap<SubjectBack, Subject>();


            //2-Department
            CreateMap<Department, DepartmentDTO>();
            CreateMap<DepartmentDTO, Department>();

            CreateMap<Department, DepartmentBack>();
            CreateMap<DepartmentBack, Department>();

            //3-Student
            CreateMap<Student,StudentDTO>();
            CreateMap<StudentDTO, Student>();

            CreateMap<Student, StudentBack>();
            CreateMap<StudentBack, Student>();

        }
    }
}
