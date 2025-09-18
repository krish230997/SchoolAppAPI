namespace SchoolApi.Models
{
    public class Result
    {
        public int ResultId { get; set; }

        public int StudentId { get; set; }

        public int SubjectId { get; set; }
        public int ExamId { get; set; }

        public int Marks { get; set; }

        public string Grade { get; set; }


        public Student? Student { get; set; }


        public Subject? Subject { get; set; }


        public Exam? Exam { get; set; }

    }

}
