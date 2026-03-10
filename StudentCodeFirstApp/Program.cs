using Microsoft.EntityFrameworkCore;
using System;

namespace StudentCodeFirstApp
{
    public class Student
    {
        public int StudentId { get; set; }
        public string FirstName { get; set; } = "";
        public string LastName { get; set; } = "";
    }

    public class StudentContext : DbContext
    {
        public DbSet<Student> Students { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(@"Server=(localdb)\MSSQLLocalDB;Database=StudentCodeFirstDb;Trusted_Connection=True;TrustServerCertificate=True");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            try
            {
                Console.WriteLine("Program started...");

                using (var db = new StudentContext())
                {
                    Console.WriteLine("Creating database...");
                    db.Database.EnsureCreated();

                    var student = new Student
                    {
                        FirstName = "John",
                        LastName = "Smith"
                    };

                    Console.WriteLine("Adding student...");
                    db.Students.Add(student);
                    db.SaveChanges();

                    Console.WriteLine("One student added to the database.");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error:");
                Console.WriteLine(ex.Message);
                Console.WriteLine(ex.InnerException?.Message);
            }

            Console.WriteLine("Press any key to exit...");
            Console.ReadKey();
        }
    }
}