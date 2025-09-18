using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SchoolApi.DTOs;
using SchoolApi.Models;
using SchoolApi.Repo;

namespace SchoolApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StaffController : ControllerBase
    {
        private readonly StaffRepo sr;

        public StaffController(StaffRepo sr)
        {
            this.sr = sr;
        }

        // adding the data using the DTO table, bcoz at first it was giving error required field for user table, since we don't need the user table.. we are first getting the value from the DTO table and then adding the value in the Staff table by creating a new Staff obj.
        [Route("AddStaff")]
        [HttpPost]
        public IActionResult AddStaff(StaffDTO dto)
        {
            if (dto == null)
            {
                return BadRequest("Invalid staff data");
            }

            var staff = new Staff
            {
                StaffName = dto.StaffName,
                StaffPosition = dto.StaffPosition,
                UserId = dto.UserId,
            };

            sr.AddStaff(staff);
            return Ok("Staff added successfully");
        }

        // fetching all the staffs data from this staff table not from the user table..
        [Route("GetStaffs")]
        [HttpGet]
        public IActionResult GetStaffs()
        {
            var data = sr.GetStaffs();
            return Ok(data);
        }

        // Drop down user name to assign the role
        [Route("FilteredUser")]
        [HttpGet]
        public IActionResult GetFilteredUsers()
        {
            var data = sr.GetStaffName();
            return Ok(data);
        }

        // deleting the staff data from this staff table only, not from the user table..
        [Route("DeleteStaff/{id}")]
        [HttpDelete]
        public IActionResult DeleteStaff(int id)
        {
            if (id < 0)
            {
                return BadRequest("Invalid Staff Id!");
            }
            sr.DeleteStaff(id);
            return Ok("Staff Deleted successfully!!");
        }

        [Route("GetStaffById/{id}")]
        [HttpGet]
        public IActionResult GetStaffById(int id)
        {
            if (id < 0)
            {
                return BadRequest("Invalid Staff Id!");
            }
            var data = sr.GetStaffById(id);
            return Ok(data);
        }

        [Route("UpdateStaff")]
        [HttpPut]
        public IActionResult UpdateStaff(StaffDTO dto)
        {
            if (dto == null)
            {
                return BadRequest("Invalid staff data");
            }

            sr.UpdateStaff(dto);
            return Ok("Staff updated successfully!");
        }

        // filter by selected role 
        [Route("Role/{role}")]
        [HttpGet]
        public IActionResult SelectedRole(string role)
        {
            var data = sr.SelectRole(role);
            return Ok(data);
        }
    }
}
