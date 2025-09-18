using Microsoft.AspNetCore.Mvc;
using SchoolApi.Models;
using SchoolManagementSystem.Repo;
using SchoolApi.Data;
using SchoolApi.Repo;

namespace SchoolApi.Service
{
    public class NoticeService : NoticeRepo
    {
        private readonly ApplicationDbContext db;

        public NoticeService(ApplicationDbContext db)
        {
            this.db = db;
        }

        public void AddNotice(Notice n)
        {
            db.Notices.Add(n);
            db.SaveChanges();
        }

        public void DeleteNotice(int id)
        {
            var notice = db.Notices.Find(id);
            if (notice != null)
            {
                db.Notices.Remove(notice);
            }
            db.SaveChanges();
        }

        public Notice GetNoticeById(int id)
        {
            var notice = db.Notices.Find(id);
            if (notice != null)
            {
                return notice;
            }
            return null;
        }

        public List<Notice> GetNotices()
        {
            var notices = db.Notices.ToList();
            return notices;
        }

        public List<Notice> SearchNotice(string data)
        {
            var notice = db.Notices.Where(n => n.NoticeId.ToString().Contains(data) || n.Title.Contains(data) || n.Description.Contains(data) || n.Date.ToString().Contains(data)).ToList();

            if (data != null)
            {
                return notice;
            }
            else
            {
                return db.Notices.ToList();
            }
        }

        public void UpdateNotice(Notice n)
        {
            db.Notices.Update(n);
            db.SaveChanges();
        }
    }
}
