using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using College_System.Students;

namespace College_System.FluentApi
{
    public class MM_StudentsSubjects : IEntityTypeConfiguration<StudentSubject>
    {
        public void Configure(EntityTypeBuilder<StudentSubject> builder)
        {
        
            builder.HasKey(ss => new { ss.StudentID, ss.SubjectID });

            builder.HasOne(ss => ss.Student)
             .WithMany(s => s.StudentSubject)
             .HasForeignKey(ss => ss.StudentID);

            builder.HasOne(ss => ss.Subject)
              .WithMany(s => s.StudentSubject)
              .HasForeignKey(ss => ss.SubjectID);

       
        }
}
    
}
