namespace SchoolApi.DTOs
{
    public class StudentAddDTO
    {
        public int UserId { get; set; }
        public string RollNumber { get; set; }
        public int ClassId { get; set; }
        public int ParentId { get; set; }
        public DateTime DOB { get; set; }
        public string Gender { get; set; }
        public DateTime AdmissionDate { get; set; }
        public string Status { get; set; }
    }
}
