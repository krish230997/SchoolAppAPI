using SchoolApi.Data;
using SchoolApi.DTOs;
using SchoolApi.Models;
using SchoolApi.Repo;

namespace SchoolApi.Service
{
    public class StaffService : StaffRepo
    {

        private readonly ApplicationDbContext db;

        public StaffService(ApplicationDbContext db)
        {
            this.db = db;
        }
        public void AddStaff(Staff s)
        {
            db.Staffs.Add(s);
            db.SaveChanges();
        }

        public void DeleteStaff(int id)
        {
            var staff = db.Staffs.FirstOrDefault(s => s.StaffId == id);
            if (staff != null)
            {
                db.Staffs.Remove(staff);
                db.SaveChanges();
            }
        }


        public Staff GetStaffById(int id)
        {
            //var data = db.Staffs.Where(s => s.StaffId.Equals(id)).ToList();
            var data = db.Staffs.Find(id);

            if(data != null)
            {
                return data;
            }
            return null;
        }

        public List<User> GetStaffName()
        {
            var userData = db.Users.Where(u => u.Role == "Staff").ToList();
            var staffNames = db.Staffs.Select(s => s.StaffName).ToHashSet();
            var filteredUsers = userData.Where(u => !staffNames.Contains(u.FullName)).ToList();

            return filteredUsers;
        }


        public List<Staff> GetStaffs()
        {
            var data = db.Staffs.ToList();
            return data;
        }

        public List<Staff> SearchStaff(string data)
        {
            throw new NotImplementedException();
        }
        public List<Staff> SelectRole(string role)
        {
            List<Staff> data;

            if (role.Equals("AllRole"))
            {
                data = db.Staffs.ToList();
            }
            else
            {
                data = db.Staffs.Where(x => x.StaffPosition == role).ToList();
            }
            return data;
        }


        public void UpdateStaff(StaffDTO dto)
        {
            var existingStaff = db.Staffs.FirstOrDefault(s => s.StaffId == dto.StaffId);
            if (existingStaff != null)
            {
                existingStaff.StaffName = dto.StaffName;
                existingStaff.StaffPosition = dto.StaffPosition;
                existingStaff.UserId = dto.UserId;

                db.SaveChanges();
            }
        }

    }
}
