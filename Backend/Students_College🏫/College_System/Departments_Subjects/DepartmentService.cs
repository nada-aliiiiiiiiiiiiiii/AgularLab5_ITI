using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using College_System.Data;
using College_System.Subjects;
using System.Data;
using College_System.Models;

namespace College_System.Departments_Subjects
{
    public class DepartmentService : IDepartmentService
    {
        private readonly ApplicationDBContext _context;
        private readonly IMapper _mapper;

        public DepartmentService(ApplicationDBContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        // Check integr list of subjects IDs is valid
        public async Task <bool> AreSubjectsValid (List<int>SubjectsIds)
        {
            foreach (var subjectId in SubjectsIds)
            {
                if (subjectId <=0)
                {
                    return false; // Invalid format
                }

                var subjectexist = await _context.Subjects.AnyAsync(s => s.Id == subjectId);

                if (!subjectexist)
                { return false; }
            }
            return true;
        }


         //1-Get All (Each Department with own Subjects) 
         public async Task<(List<DepartmentBack>,PaginationInfo)> GetAllDepartments(int? departmentId = null, string? departmentName = null, string? subjectName = null,int PageNumber =1)
         {
             
            var query = _context.Departments
                .Include(d => d.DepartmentSubject)
                .ThenInclude(ds => ds.Subject)
                .AsQueryable();

            if (departmentId.HasValue)
            {
                query = query.Where(d => d.Id == departmentId);
            }

            if (!string.IsNullOrEmpty(departmentName))
            {
                query = query.Where(d => d.Department_name.Contains(departmentName));
            }

            if (!string.IsNullOrEmpty(subjectName))
            {
                query = query.Where(d => d.DepartmentSubject.Any(ds => ds.Subject.Name.Contains(subjectName)));
            }

            // Pagination
            int pageSize = 2;
            int totalItems = await query.CountAsync();
            int totalPages = (int)Math.Ceiling(totalItems / (double)pageSize);
            PageNumber = Math.Max(1, Math.Min(PageNumber, totalPages));

            var department = await query
                .OrderBy(d => d.Id)
                .Skip((PageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            var paginationInfo = new PaginationInfo
            {
                TotalPages = totalPages,
                CurrentPage = PageNumber
            };

            var departmentback = department.Select(d => new DepartmentBack
             {
                 DepartmentID = d.Id,
                 Department_name = d.Department_name,
                 Subjects = d.DepartmentSubject.Select(ds => new SubjectInfo
                 {
                     SubjectID = ds.Subject.Id,
                     SubjectName = ds.Subject.Name
                 }).ToList()
             }).ToList();


             return (departmentback,paginationInfo); 
         }
       

        //2-Create new department with subject
        public async Task<DepartmentBack> CreateDepartment([FromBody] DepartmentDTO departmentDTO)
        {
            // check list of subjects Ids is valid
            if (!await AreSubjectsValid(departmentDTO.Subjects_IDs))
            {
                throw new InvalidOperationException("Invalid subject IDs");
            }

            // check for duplicates department name
            if (_context.Departments.Any(d => d.Department_name == departmentDTO.Department_name))
            {
                throw new InvalidOperationException("A department with the same name already exists");
            }

            var department = new Department
            {
                Department_name = departmentDTO.Department_name,
                DepartmentSubject = departmentDTO.Subjects_IDs.Select(subjectId => new DepartmentSubject
                {
                    SubjectID = subjectId
                }).ToList()
            };

            _context.Departments.Add(department);
            await _context.SaveChangesAsync();

            //x-update info 
            department = await _context.Departments
                .Include(s => s.DepartmentSubject)
                .ThenInclude(s => s.Subject)
                .FirstOrDefaultAsync(s => s.Id == department.Id);

            var departmentBack = new DepartmentBack
            {
                DepartmentID= department.Id,
                Department_name = department.Department_name,
                Subjects = department.DepartmentSubject.Select(ds => new SubjectInfo
                {
                    SubjectID = ds.Subject.Id,
                    SubjectName = ds.Subject.Name
                }).ToList()
            };

            return departmentBack;
        }


        //3-Update Department BY ID
        public async Task<DepartmentBack> UpdateDepartment(int id , [FromBody]DepartmentDTO departmentDTO)
        {
            //1-Check id
            //Retrive department info by id
            var department = await _context.Departments
                .Include(s => s.DepartmentSubject)
                .ThenInclude(s => s.Subject)
                .FirstOrDefaultAsync(s => s.Id == id);
            if (department == null)
            {
                throw new InvalidOperationException("Department Not Found");
            }


            // 2- Check name changed or not 
             if (department.Department_name!=departmentDTO.Department_name)
             {
                // check new name not in database (prevent duplicates)
                if (_context.Departments.Any(d => d.Department_name == departmentDTO.Department_name))
                {
                    throw new InvalidOperationException("A department with the same name already exists");
                }
                else
                {
                    //-assign name
                    department.Department_name = departmentDTO.Department_name;
                }

             }

            //3-check list of subjects IdDs is valid
            if (!await AreSubjectsValid(departmentDTO.Subjects_IDs))
            {
                throw new InvalidOperationException("Invalid subject IDs");
            }

            //4-remove (ungiven subject from db)
            var subjectRemove = department.DepartmentSubject
                .Where(s=>!departmentDTO.Subjects_IDs.Contains(s.SubjectID))
                .Select(s=>s.SubjectID)
                .ToList();
            foreach (var subjectid in subjectRemove)
            {
                var subjectx = department.DepartmentSubject.FirstOrDefault(s => s.SubjectID == subjectid);
                _context.Remove(subjectx);
            }

            //5-Add new subject 
            var subjectadd=departmentDTO.Subjects_IDs.Except(department.DepartmentSubject.Select(s=>s.SubjectID)).ToList();
             foreach (var subjectid in subjectadd)
             {
                department.DepartmentSubject.Add(new DepartmentSubject
                {
                    SubjectID = subjectid
                });
             }

             //6-save 
             await _context.SaveChangesAsync();

            //x-update info 
            department = await _context.Departments
                .Include(s => s.DepartmentSubject)
                .ThenInclude(s => s.Subject)
                .FirstOrDefaultAsync(s => s.Id == department.Id);

            //return 
            var departmentBack = new DepartmentBack
            {
                DepartmentID = department?.Id?? 0,
                Department_name = department?.Department_name ?? string.Empty,
                Subjects = department.DepartmentSubject.Select(ds => new SubjectInfo
                {
                    SubjectID = ds.Subject.Id,
                    SubjectName = ds.Subject.Name
                }).ToList()
            };


            return departmentBack;

        }

       

        //4-Remove Department by id
        public async Task<bool> DeleteDepartment(int id)
        {
            var department = await _context.Departments.FindAsync(id);

            if (department == null)
            {
                throw new InvalidOperationException("Department not found");
            }

            _context.Departments.Remove(department);
            await _context.SaveChangesAsync();

            return true;
        }

    }
}
