using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SchoolApi.Models
{
    public class Teacher
    {
        public int TeacherId { get; set; }

        [ForeignKey("User")]
        public int UserId { get; set; }

        public string TeacherName { get; set; }

        [Required]
        [StringLength(100)]
        public string Qualification { get; set; }

        public string Specialization { get; set; }

        public DateTime JoiningDate { get; set; }


        public User? User { get; set; }

        public ICollection<Subject> Subjects { get; set; } = new List<Subject>();
    }
}
