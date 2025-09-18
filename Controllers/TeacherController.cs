using Microsoft.AspNetCore.Http;

using Microsoft.AspNetCore.Mvc;

using SchoolApi.DTOs;

using SchoolApi.Models;

using SchoolApi.Repo;



namespace SchoolApi.Controllers

{

    [Route("api/[controller]")]

    [ApiController]

    public class TeacherController : ControllerBase

    {

        private readonly TeacherRepo tr;



        public TeacherController(TeacherRepo tr)

        {

            this.tr = tr;

        }



        // adding the data using the DTO table, bcoz at first it was giving error required field for user table, since we don't need the user table.. we are first getting the value from the DTO table and then adding the value in the Staff table by creating a new Staff obj.

        [Route("AddTeacher")]

        [HttpPost]

        public IActionResult AddTeacher(TeacherDTO dto)

        {

            if (dto == null)

            {

                return BadRequest("Invalid Teacher data");

            }



            var t = new Teacher

            {

                TeacherName = dto.TeacherName,

                Qualification = dto.Qualification,

                JoiningDate = dto.JoiningDate,

                Specialization = dto.Specialization,

                UserId = dto.UserId

            };



            tr.AddTeacher(t);

            return Ok("Teacher added successfully");

        }



        // fetching all the staffs data from this staff table not from the user table..

        [Route("GetTeacher")]

        [HttpGet]

        public IActionResult GetTeacher()

        {

            var data = tr.GetTeacher();

            return Ok(data);

        }



        // Drop down user name to assign the role

        [Route("FilteredUser")]

        [HttpGet]

        public IActionResult GetFilteredUsers()

        {

            var data = tr.GetTeacherName();

            return Ok(data);

        }



        // deleting the staff data from this staff table only, not from the user table..

        [Route("DeleteTeacher/{id}")]

        [HttpDelete]

        public IActionResult DeleteTeacher(int id)

        {

            if (id < 0)

            {

                return BadRequest("Invalid Teacher Id!");

            }

            tr.DeleteTeacher(id);

            return Ok("Teacher Deleted successfully!!");

        }



        [Route("GetTeacherById/{id}")]

        [HttpGet]

        public IActionResult GetTeacherById(int id)

        {

            if (id < 0)

            {

                return BadRequest("Invalid Teacher Id!");

            }

            var data = tr.GetTeacherById(id);

            return Ok(data);

        }



        [Route("UpdateTeacher")]

        [HttpPut]

        public IActionResult UpdateParent(TeacherDTO dto)

        {

            if (dto == null)

            {

                return BadRequest("Invalid Teacher data");

            }



            tr.UpdateTeacher(dto);

            return Ok("Teacher updated successfully!");

        }



        //// filter by selected role 

        //[Route("Role/{role}")]

        //[HttpGet]

        //public IActionResult SelectedRole(string role)

        //{

        //    var data = tr.SelectRole(role);

        //    return Ok(data);

        //}

    }

}