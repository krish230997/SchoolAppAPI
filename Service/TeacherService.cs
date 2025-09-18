using SchoolApi.Data;
using SchoolApi.DTOs;
using SchoolApi.Models;
using SchoolApi.Repo;

namespace SchoolApi.Service
{
    public class TeacherService : TeacherRepo
    {
        private readonly ApplicationDbContext db;

        public TeacherService(ApplicationDbContext db)
        {
            this.db = db;
        }
        public void AddTeacher(Teacher s)
        {
            db.Teachers.Add(s);
            db.SaveChanges();
        }

        public void DeleteTeacher(int id)
        {
            var teacher = db.Teachers.FirstOrDefault(s => s.TeacherId == id);
            if (teacher != null)
            {
                db.Teachers.Remove(teacher); // Corrected to remove from the Teachers DbSet
                db.SaveChanges();
            }
        }



        public Teacher GetTeacherById(int id)
        {
            //var data = db.Staffs.Where(s => s.StaffId.Equals(id)).ToList();
            var data = db.Teachers.Find(id);

            if (data != null)
            {
                return data;
            }
            return null;
        }

        public List<User> GetTeacherName()
        {
            var userData = db.Users.Where(u => u.Role == "Teacher").ToList();
            var teacherNames = db.Teachers.Select(s => s.TeacherName).ToHashSet();
            var filteredUsers = userData.Where(u => !teacherNames.Contains(u.FullName)).ToList();

            return filteredUsers;
        }


        public List<Teacher> GetTeacher()
        {
            var data = db.Teachers.ToList();
            return data;
        }

        //public List<Teacher> SearchTeacher(string data)
        //{
        //    throw new NotImplementedException();
        //}
        //public List<Teacher> SelectRole(string role)
        //{
        //    List<Staff> data;

        //    if (role.Equals("AllRole"))
        //    {
        //        data = db.Staffs.ToList();
        //    }
        //    else
        //    {
        //        data = db.Staffs.Where(x => x.StaffPosition == role).ToList();
        //    }
        //    return data;
        //}


        public void UpdateTeacher(TeacherDTO dto)
        {
            var existingStaff = db.Teachers.FirstOrDefault(s => s.TeacherId == dto.TeacherId);
            if (existingStaff != null)
            {
                existingStaff.TeacherName = dto.TeacherName;
                existingStaff.Qualification = dto.Qualification;
                existingStaff.Specialization = dto.Specialization;
                existingStaff.JoiningDate = dto.JoiningDate;
                existingStaff.UserId = dto.UserId;

                db.SaveChanges();
            }
        }

    }
}