using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SchoolApi.Models
{
    public class Staff
    {
        [Key]
        public int StaffId { get; set; }

        [Required]
        [StringLength(100)]
        public string StaffName { get; set; }

        [Required]
        [StringLength(50)]
        public string StaffPosition { get; set; }

        [ForeignKey("user")]
        public int UserId { get; set; }

        public User? user { get; set; }
    }
}
