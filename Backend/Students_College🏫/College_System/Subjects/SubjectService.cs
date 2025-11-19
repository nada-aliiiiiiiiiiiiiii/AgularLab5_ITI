using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using College_System.Data;
using College_System.Departments_Subjects;
using College_System.Models;

namespace College_System.Subjects
{
    public class SubjectService :ISubjectService
    {
        private readonly ApplicationDBContext _context;
        private readonly IMapper _mapper;

        public SubjectService(ApplicationDBContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        //1-Get All Subject
        public async Task<(List<SubjectBack> subjects, PaginationInfo paginationInfo)> GetAllSubjects(int? SubjectId = null , string? SubjectName=null , int PageNumber =1)
        {
            var query= _context.Subjects.AsQueryable();
            if (SubjectId.HasValue)
            {
                query = query.Where(d => d.Id == SubjectId);
            }

            if (!string.IsNullOrEmpty(SubjectName))
            {
                query = query.Where(d => d.Name.Contains(SubjectName));
            }

            // Pagination
            int pageSize = 2;
            int totalItems= await query.CountAsync();
            int totalPages = (int)Math.Ceiling(totalItems/(double)pageSize);
            PageNumber=Math.Max(1,Math.Min(PageNumber, totalPages));

            var subjects = await query
                .OrderBy(d => d.Id)
                .Skip(PageNumber-1)
                .Take(pageSize)
                .ToListAsync();
            var subjectback = _mapper.Map<List<SubjectBack>>(subjects);
            var paginationInfo = new PaginationInfo
            {
                TotalPages = totalPages,
                CurrentPage = PageNumber
            };
            return (subjectback, paginationInfo);
            
        }

        //2-Create
        public async Task<SubjectBack> CreateSubject([FromBody] SubjectDTO subjectsDTO)
        {
            // duplicate name 
            if (_context.Subjects.Any(s => s.Name == subjectsDTO.Name))
            {
                throw new InvalidOperationException("The subject is aready exsist");
            }
            var subject = _mapper.Map<Subject>(subjectsDTO);
            _context.Subjects.Add(subject);
            await _context.SaveChangesAsync();
            var subjectback = _mapper.Map<SubjectBack>(subject);
            return (subjectback);
        }

        //3-Update
        public async Task<SubjectBack> UpdateSubject(int id, [FromBody] SubjectDTO subjectsDTO)
        {
            //id
            var subject = await _context.Subjects.FindAsync(id);
            if (subject == null)
            {
                throw new InvalidOperationException("Not Found this subject");
            }
            // duplicate name 
            if (_context.Subjects.Any(s => s.Name == subjectsDTO.Name))
            {
                throw new InvalidOperationException("The subject is aready exsist");
            }

            _mapper.Map(subjectsDTO, subject);
            await _context.SaveChangesAsync();
            var subjectback = _mapper.Map<SubjectBack>(_context.Subjects);

            return subjectback;
        }

        //4-Delete
        public async Task<bool> DeleteSubject(int id)
        {
            var subject = await _context.Subjects.FirstOrDefaultAsync(s => s.Id == id);
            if (subject == null)
            {
                throw new InvalidOperationException("Not Found this subject");
            }
            _context.Subjects.Remove(subject);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
