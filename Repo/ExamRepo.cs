using SchoolApi.Models;

namespace SchoolApi.Repo
{
    public interface ExamRepo
    {
        void AddExam(Exam exam);

        List<Exam> GetExams();

        void DeleteExam(int id);

        Exam GetExamById(int id);

        void UpdateExam(Exam exam);

        List<Exam> SearchExam(string data);

        List<Class> GetAllClasses();
    }
}
