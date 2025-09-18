using Microsoft.AspNetCore.Mvc.Infrastructure;
using Microsoft.EntityFrameworkCore;
using SchoolApi.Data;
using SchoolApi.Models;
using SchoolApi.Repo;

namespace SchoolApi.Service
{
    public class ResultService : ResultRepo
    {
        private readonly ApplicationDbContext db;

        public ResultService(ApplicationDbContext db)
        {
            this.db = db;
        }

        public void AddResult(Result result)
        {
            //result.Student = null;
            //result.Subject = null;
            //result.Exam = null;

            db.Results.Add(result);
            db.SaveChanges();
        }

        public List<Result> GetResultCounts()
        {
            return db.Results.ToList();
            
        }

        public List<object> GetResults()
        {

            var results = db.Results
        .Include(r => r.Student)
            .ThenInclude(s => s.User)
        .Include(r => r.Subject)
        .Include(r => r.Exam)
            .ThenInclude(e => e.Class)
        .Select(r => new
        {
            r.ResultId,
            Student = new
            {
                r.StudentId,
                User = new
                {
                    r.Student.UserId,
                    r.Student.User.FullName
                }
            },
            Subject = new
            {
                r.SubjectId,
                r.Subject.SubjectName
            },
            Exam = new
            {
                r.ExamId,
                r.Exam.ExamName,
                Class = new
                {
                    r.Exam.ClassId,
                    r.Exam.Class.ClassName
                }
            },
            r.Marks,
            r.Grade
        })
        .ToList<object>();

            return results;
        }

        public void DeleteResult(Result result)
        {
            db.Results.Remove(result);
            db.SaveChanges();
        }

        public object GetDisplayResultById(int id)
        {
            var result = db.Results
        .Include(r => r.Student)
            .ThenInclude(s => s.User)
        .Include(r => r.Subject)
        .Include(r => r.Exam)
            .ThenInclude(e => e.Class)
        .FirstOrDefault(r => r.ResultId == id);

            if (result == null)
                return null;

            return new
            {
                resultId = result.ResultId,
                studentId = result.StudentId,
                subjectId = result.SubjectId,
                examId = result.ExamId,
                marks = result.Marks,
                grade = result.Grade,
                studentName = result.Student?.User?.FullName,
                subjectName = result.Subject?.SubjectName,
                examName = result.Exam?.ExamName,
                className = result.Exam?.Class?.ClassName
            };
        }

        public Result GetResultById(int id)
        {
            return db.Results.FirstOrDefault(r => r.ResultId == id);
        }

        public void UpdateResult(Result result)
        {
            db.Results.Update(result);
            db.SaveChanges();
        }

        public List<Result> SearchResult(string data)
        {
            return db.Results
             .Include(r => r.Student)
                 .ThenInclude(s => s.User)
             .Include(r => r.Subject)
             .Include(r => r.Exam)
                 .ThenInclude(e => e.Class)
             .Where(r =>
                 r.Student.User.FullName.Contains(data) ||
                 r.Subject.SubjectName.Contains(data) ||
                 r.Exam.ExamName.Contains(data) ||
                 r.Exam.Class.ClassName.Contains(data) ||
                 r.Grade.Contains(data)
             )
             .ToList();
        }



        public List<Exam> GetExamsByClassId(int classId)
        {
            return db.Exams
                     .Where(e => e.ClassId == classId)
                     .ToList();
        }


        public List<object> GetStudentsByClassId(int classId)
        {
            return db.Students
                     .Include(s => s.User)
                     .Where(s => s.ClassId == classId)
                     .Select(s => new
                     {
                         s.StudentId,
                         s.RollNumber,
                         User = new
                         {
                             s.User.FullName
                         }
                     })
                     .ToList<object>();
        }

        public List<Subject> GetSubjectsByClassId(int classId)
        {
            return db.Subjects
                     .Where(s => s.ClassId == classId)
                     .ToList();
        }

        public List<Class> GetAllClasses()
        {
            return db.Classes
             .GroupBy(c => c.ClassName)
             .Select(g => g.First())
             .ToList();
        }
    }
}
