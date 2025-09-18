using SchoolApi.DTOs;
using SchoolApi.Models;

namespace SchoolApi.Repo
{
    public interface StudentRepo
    {
        public void AddStudent(StudentAddDTO s);
        Task<List<StudentDTO>> GetAllStudentsAsync();
        public void DeleteStudent(int id);
        public Student GetStudentById(int id);
        public void UpdateStudent(Student dto);
        public List<Student> SearchStudent(string data);
        public List<User> GetStudentName();
        public List<Student> FilterByClassId(int id);
        public List<Class> GetAllClassForStudent();
        public List<Parent> GetAllUserWhereRoleParent();
    }
}
