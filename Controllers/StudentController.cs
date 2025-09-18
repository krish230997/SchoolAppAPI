using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SchoolApi.DTOs;
using SchoolApi.Models;
using SchoolApi.Repo;

namespace SchoolApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentController : ControllerBase
    {
        private readonly StudentRepo sr;

        public StudentController(StudentRepo sr)
        {
            this.sr = sr;
        }

        [Route("AddStudent")]
        [HttpPost]
        public IActionResult AddStudnet(StudentAddDTO dto)
        {
            sr.AddStudent(dto);
            return Ok("Student added successfully");
        }

        // get all students
        [HttpGet]
        [Route("GetAllStudent")]
        public async Task<IActionResult> GetStudent()
        {
            var students = await sr.GetAllStudentsAsync();
            return Ok(students);
        }

        // student Role user 
        [Route("FilteredUser")]
        [HttpGet]
        public IActionResult GetFilteredUsers()
        {
            var data = sr.GetStudentName();
            return Ok(data);
        }

        // delete Student
        [Route("DeleteStudent")]
        [HttpDelete]
        public IActionResult DeleteStudent(int id)
        {
            sr.DeleteStudent(id);
            return Ok("Deleted Succesfully");
        }

        // Get student By Id
        [Route("GetStudentById")]
        [HttpGet]
        public IActionResult GetStudentById(int id)
        {
            var student = sr.GetStudentById(id);
            if (student != null)
            {
                return Ok(student);
            }
            return NotFound("Student Not Found");
        }

        [Route("GetClassStudent")]
        [HttpGet]
        public IActionResult GetAllClassForStudent()
        {
            var classes = sr.GetAllClassForStudent();
            return Ok(classes);
        }

        [Route("GetParentStudent")]
        [HttpGet]
        public IActionResult GetParentStudent()
        {
            var user = sr.GetAllUserWhereRoleParent();
            return Ok(user);
        }


        // Update Student
        // [Route("UpdateStudent")]
        // [HttpPut]
        // public IActionResult UpdateStudent(StudentDTO dto)
        // {

        //     if (dto == null)
        //     {
        //         return BadRequest("Invalid Subject data");
        //     }

        //     var student = new Student
        //     {
        //         StudentId = dto.StudentId,
        //         UserId = dto.UserId,
        //         RollNumber = dto.RollNumber,
        //         ClassId = dto.ClassId,
        //         ParentId = dto.ParentId,
        //         DOB = dto.DOB,
        //         Gender = dto.Gender,
        //         AdmissionDate = dto.AdmissionDate,
        //         status = dto.status
        //     };

        //     sr.UpdateStudent(student);
        //     return Ok("Student updated successfully!");
        // }
    }
}
