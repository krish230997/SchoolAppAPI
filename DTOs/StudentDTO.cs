namespace SchoolApi.DTOs
{
    public class StudentDTO
    {
        public int StudentId { get; set; }

        public string RollNumber { get; set; }
        public string FullName { get; set; }          // From User
        public string ClassName { get; set; }
        public string ParentName { get; set; }

        public string DOB { get; set; }

        public string Gender { get; set; }

        public string AdmissionDate { get; set; }
        public string status { get; set; }
    }
}
