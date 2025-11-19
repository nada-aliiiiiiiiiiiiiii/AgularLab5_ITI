using Microsoft.EntityFrameworkCore;
using SQLitePCL;
using College_System.Data;
using College_System.Departments_Subjects;
using College_System.Students;
using System.Data;
using College_System.Models;
using College_System.Subjects;

namespace College_System.Services
{
    public class StudentService : IStudentService
    {
        public readonly ApplicationDBContext _context;

        public StudentService(ApplicationDBContext context)
        {
            _context = context;
        }

        // Valid Subjects IDS
        public async Task<bool> AreSubjectsValid(List<int> subjectIds)
        {
            foreach (var subjectId in subjectIds)
            {
                if (subjectId <= 0)
                {
                    return false; // Invalid subject ID format or non-positive integer
                }

                var subjectExists = await _context.Subjects.AnyAsync(s => s.Id == subjectId);

                if (!subjectExists)
                {
                    return false; // Subject with the given ID does not exist in the database
                }
            }

            return true;
        }

        //Grade [1:4]
        public bool IsGradeValid(int grade)
        {
            return grade >= 1 && grade <= 4;
        }

        //Gpa [1,0:4.0]
        public bool IsGPAValid(double gpa)
        {
            return gpa >= 0.0 && gpa <= 4.0;
        }

        //1-Get All Student
        public async Task<(List<StudentBack> students, PaginationInfo paginationInfo)> GetAllStudents(int? StudentId = null, string? StudentFirstname = null, string? DepartmentName = null, string? SubjectName = null, int PageNumber = 1)
        {
            var query = _context.Students
                .Include(s => s.Department)
                .Include(s => s.StudentSubject)
                .ThenInclude(ss => ss.Subject)
                .AsQueryable();

            if (StudentId.HasValue)
            {
                query = query.Where(s => s.Id == StudentId);
            }

            if (!string.IsNullOrEmpty(StudentFirstname))
            {
                query = query.Where(s => s.FirstName.Contains(StudentFirstname));
            }

            if (!string.IsNullOrEmpty(DepartmentName))
            {
                query = query.Where(s => s.Department.Department_name.Contains(DepartmentName));
            }

            if (!string.IsNullOrEmpty(SubjectName))
            {
                query = query.Where(s => s.StudentSubject.Any(ss => ss.Subject.Name.Contains(SubjectName)));
            }

            // Pagination
            int pageSize = 2;
            int totalItems = await query.CountAsync();
            int totalPages = (int)Math.Ceiling(totalItems / (double)pageSize);
            PageNumber = Math.Max(1, Math.Min(PageNumber, totalPages));

            var students = await query
                .OrderBy(d => d.Id)
                .Skip((PageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            var paginationInfo = new PaginationInfo
            {
                TotalPages = totalPages,
                CurrentPage = PageNumber
            };

            return (students.Select(s => new StudentBack
            {
                StudentID = s.Id,
                Name = $"{s.FirstName} {s.LastName}",
                GPA = s.GPA,
                Grade = s.Grade,
                Department_Name = s.Department?.Department_name,
                Subjects_Names = s.StudentSubject.Select(ss => ss.Subject?.Name).ToList()
            }).ToList(), paginationInfo);
        }



        //2-Get By ID
        public async Task<StudentBack> GetStudentById(int studentId)
        {
            var student = await _context.Students
                .Include(s => s.Department)
                .Include(s => s.StudentSubject)
                .ThenInclude(ss => ss.Subject)
                .FirstOrDefaultAsync(s => s.Id == studentId);

            if (student == null)
                return null;

            return new StudentBack
            {
                StudentID = student.Id,
                Name = $"{student.FirstName} {student.LastName}",
                GPA = student.GPA,
                Grade = student.Grade,
                Department_Name = student.Department?.Department_name,
                Subjects_Names = student.StudentSubject.Select(ss => ss.Subject?.Name).ToList()
            };
        }

        //3-Create New Student
        public async Task<StudentBack> CreateStudent(StudentDTO studentDTO)
        {
            // valid Subjects IDs
            if (!await AreSubjectsValid(studentDTO.Subjects_IDs))
            {
                throw new InvalidOperationException("The subjects id not found");
            }

            // Grade [1:4]
            if (!IsGradeValid(studentDTO.Grade))
            {
                throw new InvalidOperationException("The Grade must be a number from 1 to 4");
            }

            //GPA [1.0:4.0]
            if (!IsGPAValid(studentDTO.GPA))
            {
                throw new InvalidOperationException("The GPA must be between 0.0 and 4.0");
            }

            //No Duplicates Name
            if ((_context.Students.Any(s => s.FirstName == studentDTO.FirstName)) && (_context.Students.Any(s => s.LastName == studentDTO.LastName)))
            {
                throw new InvalidOperationException("The name already exists");
            }

            //Department 
            if (!await _context.Departments.AnyAsync(d => d.Id == studentDTO.Department_ID))
            {
                throw new InvalidOperationException("The Department not found");
            }

            // Subjects in Department
            var subjectsExistInDepartment = await _context.DepartmentSubjects
           .Where(ds => ds.DepartmentID == studentDTO.Department_ID)
           .Select(ds => ds.SubjectID)
           .AllAsync(subjectId => studentDTO.Subjects_IDs.Contains(subjectId));

            if (!subjectsExistInDepartment)
            {
                throw new InvalidOperationException("Not all subject IDs exist in department.");
            }

            var student = new Student
            {
                FirstName = studentDTO.FirstName,
                LastName = studentDTO.LastName,
                GPA = studentDTO.GPA,
                Grade = studentDTO.Grade,
                DepartmentID = studentDTO.Department_ID,
                StudentSubject = studentDTO.Subjects_IDs.Select(subjectId => new StudentSubject { SubjectID = subjectId }).ToList()
            };



            _context.Students.Add(student);
            await _context.SaveChangesAsync();

            //x-update ino
            student = await _context.Students
               .Include(s => s.Department)
               .Include(s => s.StudentSubject)
               .ThenInclude(ss => ss.Subject)
               .FirstOrDefaultAsync(s => s.Id == student.Id);

            return new StudentBack
            {
                StudentID = student.Id,
                Name = $"{student.FirstName} {student.LastName}",
                GPA = student.GPA,
                Grade = student.Grade,
                Department_Name = student.Department?.Department_name,
                Subjects_Names = student.StudentSubject.Select(ss => ss.Subject?.Name).ToList()
            };
        }

        //4-Update student BY ID
        public async Task<StudentBack> UpdateStudent(int studentId, StudentDTO studentDTO)
        {
            var student = await _context.Students
               .Include(s => s.Department) 
               .Include(s => s.StudentSubject)
               .ThenInclude(ss => ss.Subject)
               .FirstOrDefaultAsync(s => s.Id == studentId);

            if (student == null)
            {
                throw new InvalidOperationException($"Not Found Student With ID {student.Id} ");
            }
            //valid Subjects IDS
            if (!await AreSubjectsValid(studentDTO.Subjects_IDs))
            {
                throw new InvalidOperationException("The subjects id not found");
            }
            //Grade
            if (!IsGradeValid(studentDTO.Grade))
            {
                throw new InvalidOperationException("The Grade must be a number from 1 to 4");
            }
            //GPA
            if (!IsGPAValid(studentDTO.GPA))
            {
                throw new InvalidOperationException("The GPA must be between 0.0 and 4.0");
            }

            //Department 
            if (!await _context.Departments.AnyAsync(d => d.Id == studentDTO.Department_ID))
            {
                throw new InvalidOperationException("The Department not found");
            }

            // Subjects in Department
            var subjectsExistInDepartment = await _context.DepartmentSubjects
           .Where(ds => ds.DepartmentID == studentDTO.Department_ID)
           .Select(ds => ds.SubjectID)
           .AllAsync(subjectId => studentDTO.Subjects_IDs.Contains(subjectId));

            if (!subjectsExistInDepartment)
            {
                throw new InvalidOperationException("Not all subject IDs exist in department.");
            }


            student.FirstName = studentDTO.FirstName;
            student.LastName = studentDTO.LastName;
            student.GPA = studentDTO.GPA;
            student.Grade = studentDTO.Grade;
            student.DepartmentID = studentDTO.Department_ID;


            //remove (ungiven subject from db)
            var subjectRemove = student.StudentSubject.Select(ss => ss.SubjectID).Except(studentDTO.Subjects_IDs);

            foreach (var subjectid in subjectRemove)
            {
                var subjectx = student.StudentSubject.FirstOrDefault(s => s.SubjectID == subjectid);
                _context.Remove(subjectx);
            }

            //Add new subject 
            var subjectadd = studentDTO.Subjects_IDs.Except(student.StudentSubject.Select(ss => ss.SubjectID));
            foreach (var subjectid in subjectadd)
            {
                student.StudentSubject.Add(new StudentSubject { SubjectID = subjectid });
            }
            

            await _context.SaveChangesAsync();

            //x-update ino
            student = await _context.Students
               .Include(s => s.Department)
               .Include(s => s.StudentSubject)
               .ThenInclude(ss => ss.Subject)
               .FirstOrDefaultAsync(s => s.Id == student.Id);

            return new StudentBack
            {
                StudentID = student.Id,
                Name = $"{student.FirstName} {student.LastName}",
                GPA = student.GPA,
                Grade = student.Grade,
                Department_Name = student.Department?.Department_name,
                Subjects_Names = student.StudentSubject.Select(ss => ss.Subject?.Name).ToList()
            };
        }

        //5-Delete Student
        public async Task<bool> DeleteStudent(int studentId)
        {
            var student = await _context.Students.FindAsync(studentId);

            if (student == null)
                return false;

            _context.Students.Remove(student);
            await _context.SaveChangesAsync();

            return true;
        }
    }
}
