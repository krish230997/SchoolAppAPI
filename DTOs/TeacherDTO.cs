using System.ComponentModel.DataAnnotations;

namespace SchoolApi.DTOs
{
    public class TeacherDTO
    {
        public int TeacherId { get; set; }

        public string TeacherName { get; set; }

        public string Qualification { get; set; }

        public string Specialization { get; set; }

        public DateTime JoiningDate { get; set; }

        public int UserId { get; set; }

    }
}
