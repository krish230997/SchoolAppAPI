using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SchoolApi.Models
{
    public class Subject
    {
        public int SubjectId { get; set; }

        [Required]
        [StringLength(100)]
        public string SubjectName { get; set; }

        [ForeignKey("Class")]
        public int ClassId { get; set; }

        public string status { get; set; }

        public Class Class { get; set; }

        // public int TeacherId { get; set; }
        // public Teacher Teacher { get; set; }
    }
}
