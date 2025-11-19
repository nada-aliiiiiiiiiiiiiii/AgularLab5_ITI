using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using College_System.Departments_Subjects;
using College_System.Subjects;
using System.Reflection.Emit;

namespace College_System.FluentApi
{
    public class MM_DeparttmentsSubjects : IEntityTypeConfiguration<DepartmentSubject>
    {
        public void Configure(EntityTypeBuilder<DepartmentSubject> builder)
        {
           
            builder.HasKey(ds => new { ds.SubjectID, ds.DepartmentID });

            builder.HasOne(ds => ds.Subject)
                .WithMany(s => s.DepartmentSubject)
                .HasForeignKey(ds => ds.SubjectID);

            builder.HasOne(ds => ds.Department)
                .WithMany(d => d.DepartmentSubject)
                .HasForeignKey(ds => ds.DepartmentID);

            
        }
    }

}
