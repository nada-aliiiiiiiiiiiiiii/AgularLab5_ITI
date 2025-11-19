using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using College_System.Departments_Subjects;
using College_System.FluentApi;
using College_System.Students;
using College_System.Subjects;
using System.Reflection.Emit;

namespace College_System.Data
{
    public class ApplicationDBContext :IdentityDbContext<IdentityUser>
    {
        public ApplicationDBContext(DbContextOptions<ApplicationDBContext>options) : base (options)
        {
            
        }

        public DbSet<Subject> Subjects { get; set; }
        public DbSet<Department> Departments { get; set; }
        public DbSet<Student> Students { get; set; }

        public DbSet<DepartmentSubject> DepartmentSubjects { get; set; }
        public DbSet<StudentSubject> StudentSubjects { get; set; }
        protected override void OnModelCreating(ModelBuilder builder)
        {
            // Roles
            base.OnModelCreating(builder);
            SeedRoles(builder);

            // Fluent Api

            //uninue Subject Name
            builder.Entity<Subject>()
                .HasIndex(s => s.Name)
                .IsUnique();

            //unique Department Name
            builder.Entity<Department>()
                .HasIndex(s => s.Department_name)
                .IsUnique();


            //apply Fluent Api
            builder.ApplyConfiguration(new MM_DeparttmentsSubjects());
            builder.ApplyConfiguration(new MM_StudentsSubjects());
            builder.ApplyConfiguration(new OM_StudentDepartments());

        }

        // Seed Roles
        private void SeedRoles (ModelBuilder builder) 
        { 
            builder.Entity<IdentityRole>().HasData
                (
                new IdentityRole() { Name ="Admin" , ConcurrencyStamp="1" , NormalizedName="Admin"},
                new IdentityRole() { Name = "Student", ConcurrencyStamp = "2", NormalizedName = "Student" }
                );
        }

        
    }
}
