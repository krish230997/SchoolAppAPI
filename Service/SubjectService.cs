using Microsoft.EntityFrameworkCore;
using SchoolApi.Data;
using SchoolApi.DTOs;
using SchoolApi.Models;
using SchoolApi.Repo;

namespace SchoolApi.Service
{
    public class SubjectService : SubjectRepo
    {

        private readonly ApplicationDbContext db;

        public SubjectService(ApplicationDbContext db)
        {
            this.db = db;
        }

        public void AddSubject(Subject s)
        {
            db.Subjects.Add(s);
            db.SaveChanges();
        }

        public void DeleteSubject(int id)
        {
            var subject = db.Subjects.Find(id);
            if (subject != null)
            {
                subject.status = "InActive";
                db.Subjects.Update(subject);
                db.SaveChanges();
            }
        }

        public List<Subject> GetAllSubjects()
        {
            var data = db.Subjects.Where(s => s.status.Equals("Active")).ToList();
            return data;
        }

        public Subject GetSubjectById(int id)
        {
            var subject = db.Subjects.Find(id);
            if (subject != null)
            {
                return subject;
            }
            return null;
        }


        public void UpdateSubject(Subject s)
        {
            db.Subjects.Update(s);
            db.SaveChanges();
        }

        public List<SubjectDTO> SearchSubject(string data)
        {
            var query = db.Subjects.Include(s => s.Class).AsQueryable();

            if (!string.IsNullOrWhiteSpace(data))
            {
                query = query.Where(s =>
                    s.SubjectId.ToString().Contains(data) ||
                    s.SubjectName.Contains(data) ||
                    s.Class.ClassName.Contains(data) ||
                    s.Class.Section.Contains(data));
            }

            return query.Select(s => new SubjectDTO
            {
                SubjectId = s.SubjectId,
                SubjectName = s.SubjectName,
                ClassId = s.ClassId,
                status = s.status
            }).ToList();
        }
    }
}
