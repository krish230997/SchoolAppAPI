using Microsoft.EntityFrameworkCore;
using SchoolApi.Data;
using SchoolApi.DTOs;
using SchoolApi.Models;
using SchoolApi.Repo;

namespace SchoolApi.Service
{
    public class StudentService : StudentRepo
    {

        private readonly ApplicationDbContext db;

        public StudentService(ApplicationDbContext db)
        {
            this.db = db;
        }

        public void AddStudent(StudentAddDTO dto)
        {
            var currentClass = db.Classes.FirstOrDefault(c => c.ClassId == dto.ClassId);
            if (currentClass == null)
                throw new Exception("Class not found");

            var duplicateRoll = db.Students
                .Include(s => s.Class)
                .Any(s => s.RollNumber == dto.RollNumber &&
                          s.Class.ClassName.ToLower() == currentClass.ClassName.ToLower() &&
                          s.Class.Section.ToLower() == currentClass.Section.ToLower());

            if (duplicateRoll)
            {
                throw new Exception($"Roll number {dto.RollNumber} already exists in {currentClass.ClassName}-{currentClass.Section}");
            }

            var student = new Student
            {
                UserId = dto.UserId,
                RollNumber = dto.RollNumber,
                ClassId = dto.ClassId,
                ParentId = dto.ParentId,
                DOB = dto.DOB,
                Gender = dto.Gender,
                AdmissionDate = dto.AdmissionDate,
                status = dto.Status
            };

            db.Students.Add(student);
            db.SaveChanges();
        }
        public void DeleteStudent(int id)
        {
            var student = db.Students.Find(id);
            if (student != null)
            {
                student.status = "InActive";
                db.Students.Update(student);
                db.SaveChanges();
            }
        }

        public List<Student> FilterByClassId(int id)
        {
            throw new NotImplementedException();
        }
        public async Task<List<StudentDTO>> GetAllStudentsAsync()
        {
            var students = await db.Students.ToListAsync();
            var studentDTOs = new List<StudentDTO>();

            foreach (var student in students)
            {
                var user = await db.Users.FindAsync(student.UserId);

                if (user == null || !student.status.Equals("Active"))
                    continue;

                var cls = await db.Classes.FindAsync(student.ClassId);
                var parent = await db.Parents.FindAsync(student.ParentId);

                studentDTOs.Add(new StudentDTO
                {
                    StudentId = student.StudentId,
                    RollNumber = student.RollNumber,
                    FullName = user.FullName,
                    ClassName = cls != null ? $"{cls.ClassName} - {cls.Section}" : "N/A",
                    ParentName = parent?.Name ?? "N/A",
                    DOB = student.DOB.ToString("yyyy-MM-dd"),
                    Gender = student.Gender,
                    AdmissionDate = student.AdmissionDate.ToString("yyyy-MM-dd"),
                    status = student.status
                });
            }

            return studentDTOs;
        }
        public Student GetStudentById(int id)
        {
            var student = db.Students.Find(id);
            if (student != null)
            {
                return student;
            }
            return null;
        }

        public List<User> GetStudentName()
        {
            var studentUserIds = db.Students.Select(s => s.UserId).ToHashSet();

            var filteredUsers = db.Users
                .Where(u => u.Role == "Student" && u.status == "Active" && !studentUserIds.Contains(u.UserId))
                .ToList();

            return filteredUsers;
        }

        public List<Student> SearchStudent(string data)
        {
            throw new NotImplementedException();
        }

        public void UpdateStudent(Student s)
        {
            db.Students.Update(s);
            db.SaveChanges();
        }

        public List<Class> GetAllClassForStudent()
        {
            var cls = db.Classes
                .Select(c => new Class
                {
                    ClassId = c.ClassId,
                    ClassName = c.ClassName,
                    Section = c.Section
                })
                .ToList();
            return cls;
        }


        public List<Parent> GetAllUserWhereRoleParent()
        {
            var par = db.Parents.Where(u => u.status.Equals("Active")).ToList();
            return par;
        }
    }
}
