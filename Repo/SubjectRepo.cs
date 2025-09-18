using SchoolApi.DTOs;
using SchoolApi.Models;

namespace SchoolApi.Repo
{
    public interface SubjectRepo
    {
        public void AddSubject(Subject s);
        public List<Subject> GetAllSubjects();
        public void DeleteSubject(int id);
        public Subject GetSubjectById(int id);
        public void UpdateSubject(Subject s);
        public List<SubjectDTO> SearchSubject(string data);
    }
}
