using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace SchoolApi.Models
{
    public class Transport
    {
        [Key]
        public int TransportId { get; set; }

        [Required]
        [StringLength(100)]
        public string RouteName { get; set; }

        [Required]
        [StringLength(20)]
        public string VehicleNumber { get; set; }

        [Required]
        [StringLength(100)]
        public string DriverName { get; set; }
    }
}
