using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SchoolApi.Data;
using SchoolApi.Models;
using SchoolApi.Repo;

namespace SchoolApi.Service
{
    public class ExamService : ExamRepo
    {

        private readonly ApplicationDbContext db;

        public ExamService(ApplicationDbContext db)
        {
            this.db = db;
        }

        public void AddExam(Exam exam)
        {
            exam.Class = null;
            db.Exams.Add(exam);
            db.SaveChanges();
        }

        public void DeleteExam(int id)
        {
            var exam = db.Exams.Find(id);
            if (exam != null)
            {
                db.Exams.Remove(exam);
                db.SaveChanges();
            }
        }

        public Exam GetExamById(int id)
        {
            return db.Exams.Find(id);
        }

        public List<Exam> GetExams()
        {
            return db.Exams
              .Include(e => e.Class) 
              .ToList();
        }

        public List<Exam> SearchExam(string data)
        {
            var exams = db.Exams.Where(e =>
                e.ExamId.ToString().Contains(data) ||
                e.ExamName.Contains(data) ||
                e.ExamDate.ToString().Contains(data)
            ).ToList();

            return data != null ? exams : db.Exams.ToList();
        }

        public void UpdateExam( Exam exam)
        {
            //db.Exams.Update(exam);
            //db.SaveChanges();

            var existingExam = db.Exams.Find(exam.ExamId);

            if (existingExam != null)
            {
                // Update only necessary fields
                existingExam.ExamName = exam.ExamName;
                existingExam.ClassId = exam.ClassId;
                existingExam.ExamDate = exam.ExamDate;

                // Do not touch navigation properties like `Class` or `Results`

                db.SaveChanges();
            }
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

