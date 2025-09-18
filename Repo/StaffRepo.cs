using SchoolApi.DTOs;
using SchoolApi.Models;

namespace SchoolApi.Repo
{
    public interface StaffRepo
    {
        public void AddStaff(Staff s);
        public List<Staff> GetStaffs();
        public void DeleteStaff(int id);
        public Staff GetStaffById(int id);
        public void UpdateStaff(StaffDTO dto);
        public List<Staff> SearchStaff(string data);
        public List<User> GetStaffName();
        public List<Staff> SelectRole(string role);
    }
}
