using System.ComponentModel.DataAnnotations;

namespace SchoolApi.Models
{
    public class Class
    {
        public int ClassId { get; set; }

        [Required]
        [StringLength(50)]
        public string ClassName { get; set; }

        [StringLength(10)]
        public string Section { get; set; }

        public string status { get; set; }

        public ICollection<Subject> Subjects { get; set; } = new List<Subject>();
        public ICollection<Student> Students { get; set; } = new List<Student>();
    }
}
