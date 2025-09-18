using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace SchoolApi.Models
{
    public class User
    {
        public int UserId { get; set; }

        [Required]
        [StringLength(100)]
        public string FullName { get; set; }

        [Required]
        [EmailAddress]
        public string Email { get; set; }

        [StringLength(255, MinimumLength = 6)]
        public string Password { get; set; } = "123456";

        [Required]
        public string Role { get; set; }//Parent Admin Staff Student

        [Phone]
        public string Phone { get; set; }

        public string Address { get; set; }

        public string status { get; set; } = "Active";

        public DateTime CreatedAt { get; set; }

        public ICollection<Student> Students { get; set; } = new List<Student>();
        public ICollection<Teacher> Teachers { get; set; } = new List<Teacher>();

    }
}
