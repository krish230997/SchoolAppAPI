using System.ComponentModel.DataAnnotations;

namespace SchoolApi.Models
{
    public class Attendance
    {
        public int AttendanceId { get; set; }

        [Required]
        public int UserId { get; set; }

        public DateTime Date { get; set; }

        [Required]
        public string Status { get; set; }

        public User User { get; set; }
    }
}
