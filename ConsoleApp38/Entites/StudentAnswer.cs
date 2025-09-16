using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp38.Entites
{
    public class StudentAnswer
    {
        public int Id { get; set; }

        [Required, MaxLength(2000)]
        public string AnswerText { get; set; }

        public char? SelectedOption { get; set; }

        public bool? BooleanAnswer { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        public decimal? MarksObtained { get; set; }

        [Required]
        public DateTime SubmittedAt { get; set; }

        public int ExamAttemptId { get; set; }
        public ExamAttempt ExamAttempt { get; set; }

        public int QuestionId { get; set; }
        public Question Question { get; set; }
    }

}
