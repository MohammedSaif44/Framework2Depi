using ConsoleApp38.Entites;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp38.Data
{
   
        public class ExaminationDbContext : DbContext
        {
            public ExaminationDbContext(DbContextOptions<ExaminationDbContext> options)
                : base(options) { }

            public DbSet<Course> Courses { get; set; }
            public DbSet<Student> Students { get; set; }
            public DbSet<Instructor> Instructors { get; set; }
            public DbSet<Exam> Exams { get; set; }
            public DbSet<Question> Questions { get; set; }
            public DbSet<MultipleChoiceQuestion> MultipleChoiceQuestions { get; set; }
            public DbSet<TrueFalseQuestion> TrueFalseQuestions { get; set; }
            public DbSet<EssayQuestion> EssayQuestions { get; set; }
            public DbSet<StudentCourse> StudentCourses { get; set; }
            public DbSet<InstructorCourse> InstructorCourses { get; set; }
            public DbSet<ExamAttempt> ExamAttempts { get; set; }
            public DbSet<StudentAnswer> StudentAnswers { get; set; }

            protected override void OnModelCreating(ModelBuilder modelBuilder)
            {
                ConfigureEntities(modelBuilder);
                SeedInitialData(modelBuilder);
            }

            private void ConfigureEntities(ModelBuilder modelBuilder)
            {
                // Fluent API configurations here...
            }

            private void SeedInitialData(ModelBuilder modelBuilder)
            {
                // Initial data seeding here...
            }
        }
    }

