using System.ComponentModel.DataAnnotations;

namespace SchoolApi.Models
{

    public class Fees
    {
        [Key]
        public int FeeId { get; set; }

        [Required]
        public int StudentId { get; set; }

        [Required]
        [Range(0, 999999.99)]
        public decimal Amount { get; set; }

        [Required]
        public DateTime DueDate { get; set; }

        [Required]
        [StringLength(20)]
        public string Status { get; set; } // Paid, Pending

        public Student Student { get; set; }
    }

}
