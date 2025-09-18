using SchoolApi.Models;
namespace SchoolApi.Repo
{
    public interface ResultRepo
    {
        void AddResult(Result result);

        List<Result> GetResultCounts();
        List<object> GetResults();

        void DeleteResult(Result result);

        object GetDisplayResultById(int id);

        Result GetResultById(int id);

        void UpdateResult(Result result);

        public List<Result> SearchResult(string data);

        List<Exam> GetExamsByClassId(int classId);

        List<object> GetStudentsByClassId(int classId);

        List<Subject> GetSubjectsByClassId(int classId);

        List<Class> GetAllClasses();
    }
}
