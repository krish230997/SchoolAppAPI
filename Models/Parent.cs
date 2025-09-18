using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore.Metadata.Internal;

namespace SchoolApi.Models
{
    public class Parent
    {
        [Key]
        public int ParentId { get; set; }


        [Required]
        [StringLength(100)]
        public string Name { get; set; }

        [Required]
        [EmailAddress]
        public string Email { get; set; }

        [Required]
        [StringLength(15)]
        public string PhoneNumber { get; set; }

        public string status { get; set; } 


        public ICollection<Student> Students { get; set; } = new List<Student>();
    }
}
