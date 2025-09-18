using System.ComponentModel.DataAnnotations;

namespace SchoolApi.Models
{
    public class Exam
    {
        public int ExamId { get; set; }


        public string? ExamName { get; set; }

        public int ClassId { get; set; }

        public DateTime ExamDate { get; set; }

        public Class? Class { get; set; }

        public ICollection<Result> Results { get; set; } = new List<Result>();

    }
}
