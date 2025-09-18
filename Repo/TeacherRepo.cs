using SchoolApi.DTOs;
using SchoolApi.Models;

namespace SchoolApi.Repo
{
    public interface TeacherRepo
    {
        public void AddTeacher(Teacher s);
        public List<Teacher> GetTeacher();
        public void DeleteTeacher(int id);
        public Teacher GetTeacherById(int id);
        public void UpdateTeacher(TeacherDTO dto);
        //public List<Teacher> SearchTeacher(string data);
        public List<User> GetTeacherName();
        //public List<Teacher> SelectRole(string role);
    }
}
