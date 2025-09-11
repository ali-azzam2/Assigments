using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace EF01
{
    internal class AppDbContext : DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            //base.OnConfiguring(optionsBuilder);
            optionsBuilder.UseSqlServer("Server = .; Database = EF01; Trusted_Connection = True; TrustServerCertificate = True");
            //

        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());

            modelBuilder.Entity<Course>().
                HasMany(c => c.Instructors)
                .WithOne()
                .HasForeignKey(c => c.Course_Id);

            modelBuilder.Entity<Instructor>().
                HasMany(c => c.Courses)
                .WithOne()
                .HasForeignKey(c => c.Inst_Id);

            //modelBuilder.Entity<Instructor>()
            //    .HasOne<Department>()
            //    .WithOne()
            //    .HasForeignKey<Instructor>(i => i.Dept_Id);



        }

        public DbSet<Course> Courses { get; set; }

        public DbSet<Course_Inst> Courses_Insts { get; set; }

        public DbSet<Department> Departments { get; set; }

        public DbSet<Instructor> Instructors { get; set; }

        public DbSet<Stud_Course> Studs_Courses { get; set; }

        public DbSet<Student> Students { get; set; }

        public DbSet<Topic> Topics { get; set; }


    }
}
