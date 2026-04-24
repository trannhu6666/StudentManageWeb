using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL
{
    public class SchoolDbContext : DbContext
    {
        static SchoolDbContext()
        {
            Database.SetInitializer<SchoolDbContext>(null);
        }
        public SchoolDbContext() : base("name=SchoolDBConnStr")
        {
        }

        public DbSet<Student> Students { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<Course> Courses { get; set; }
        public DbSet<Department> Departments { get; set; }
        public DbSet<Instructor> Instructors { get; set; }
    }
}
