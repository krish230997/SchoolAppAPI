using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SchoolApi.Models
{
    public class Student
    {
        public int StudentId { get; set; }

        [Required]
        public int UserId { get; set; }

        [Required]
        [StringLength(50)]
        public string RollNumber { get; set; }

        [Required]
        public int ClassId { get; set; }

        [ForeignKey("Parent")]
        public int ParentId { get; set; }

        [Required]
        public DateTime DOB { get; set; }

        [Required]
        public string Gender { get; set; }

        [Required]
        public DateTime AdmissionDate { get; set; }

        public string status { get; set; }
        public Parent Parent { get; set; }

        public User User { get; set; }

        public Class Class { get; set; }


        public ICollection<Result> Results { get; set; } = new List<Result>();
        public ICollection<BookIssue> BookIssues { get; set; } = new List<BookIssue>();
    }
}
