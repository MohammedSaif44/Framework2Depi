using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp38.Entites
{
    public class Student
    {
        public int Id { get; set; }

        [Required, MaxLength(100)]
        public string Name { get; set; }

        [Required, EmailAddress]
        public string Email { get; set; }

        [Required, MaxLength(20)]
        public string StudentNumber { get; set; }

        [Required]
        public DateTime EnrollmentDat { get; set; }
        public bool IsActive { get; set; } = true;

        // Navigation
        public ICollection<StudentCourse> StudentCourses { get; set; }
        public ICollection<ExamAttempt> ExamAttempts { get; set; }
    }
    }
