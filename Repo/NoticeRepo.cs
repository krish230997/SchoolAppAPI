using Microsoft.EntityFrameworkCore.Infrastructure.Internal;
using SchoolApi.Models;

namespace SchoolApi.Repo
{
    public interface NoticeRepo
    {

        public void AddNotice(Notice n);

        public List<Notice> GetNotices();

        public void DeleteNotice(int id);

        public Notice GetNoticeById(int id);

        public void UpdateNotice(Notice n);

        public List<Notice> SearchNotice(string data);
    }
}
