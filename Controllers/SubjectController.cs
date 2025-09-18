using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SchoolApi.DTOs;
using SchoolApi.Models;
using SchoolApi.Repo;

namespace SchoolApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SubjectController : ControllerBase
    {
        private readonly SubjectRepo sr;

        public SubjectController(SubjectRepo sr)
        {
            this.sr = sr;
        }
        // Add Subject
        [Route("AddSubject")]
        [HttpPost]
        public IActionResult AddSubject(SubjectDTO dto)
        {
            if (dto == null)
            {
                return BadRequest("Invalid subject data");
            }

            var cls = new Subject
            {
                SubjectId = dto.SubjectId,
                SubjectName = dto.SubjectName,
                ClassId = dto.ClassId,
                status = "Active"
            };

            sr.AddSubject(cls);
            return Ok("Subject added successfully");
        }

        // Get All Subjects
        [Route("GetAllSubjects")]
        [HttpGet]
        public IActionResult GetAllSubjects()
        {
            var data = sr.GetAllSubjects();
            return Ok(data);
        }
        // Delete Subject
        [Route("DeleteSubject")]
        [HttpDelete]
        public IActionResult DeleteSubject(int id)
        {
            sr.DeleteSubject(id);
            return Ok("Deleted Succesfully");
        }
        // Get Subject By Id
        [Route("GetSubjectById")]
        [HttpGet]
        public IActionResult GetSubjectById(int id)
        {
            var subject = sr.GetSubjectById(id);
            if (subject != null)
            {
                return Ok(subject);
            }
            return NotFound("Subject Not Found");
        }
        // Update Subject
        [Route("UpdateSubject")]
        [HttpPut]
        public IActionResult UpdateSubject(SubjectDTO dto)
        {

            if (dto == null)
            {
                return BadRequest("Invalid Subject data");
            }

            var subject = new Subject
            {
                SubjectId = dto.SubjectId,
                SubjectName = dto.SubjectName,
                ClassId = dto.ClassId,
                status = "Active"
            };

            sr.UpdateSubject(subject);
            return Ok("Subject updated successfully!");
        }


        // Search Subject
        [Route("SearchSubject")]
        [HttpGet]
        public IActionResult SearchSubject(string name)
        {
            var data = sr.SearchSubject(name);
            if (data != null)
            {
                return Ok(data);
            }
            return NotFound("Subject Not Found");
        }
    }
}
