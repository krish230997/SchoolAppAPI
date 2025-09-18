using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SchoolApi.Models;
using SchoolApi.Repo;
using SchoolApi.Service;

namespace SchoolApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ResultController : ControllerBase
    {
        private readonly ResultRepo rr;

        public ResultController(ResultRepo rr)
        {
            this.rr = rr;
        }

        [HttpPost]
        [Route("AddResult")]
        public IActionResult AddResult(Result result)
        {
            rr.AddResult(result);
            return Ok("Result added successfully");
        }

        [HttpGet]
        [Route("GetResults")]
        public IActionResult GetResults()
        {
            var results = rr.GetResults();
            return Ok(results);
        }

        [HttpGet]
        [Route("GetResultCounts")]
        public IActionResult GetResultsCounts()
        {
            var results = rr.GetResultCounts();
            return Ok(results);
        }

        [HttpDelete]
        [Route("DeleteResult")]
        public IActionResult DeleteResult(int id)
        {
            var result = rr.GetResultById(id);
            if (result == null)
                return NotFound("Result not found");

            rr.DeleteResult(result); // No cast needed if return type is already Result
            return Ok("Result deleted successfully");
        }

        [HttpGet]
        [Route("GetResultById")]
        public IActionResult GetResultById(int id)
        {
            var result = rr.GetResultById(id);
            if (result == null)
                return NotFound("Result not found");

            return Ok(result);
        }

        [HttpGet]
        [Route("GetDisplayResultById")]
        public IActionResult GetDisplayResultById(int id)
        {
            var result = rr.GetDisplayResultById(id);
            if (result == null)
                return NotFound("Result not found");

            return Ok(result);
        }


        [HttpPut]
        [Route("UpdateResult")]
        public IActionResult UpdateResult(Result result)
        {
            rr.UpdateResult(result);
            return Ok("Result updated successfully");
        }

        [HttpGet]
        [Route("SearchResult")]
        public IActionResult SearchResult(string data)
        {
            var results = rr.SearchResult(data);
            return Ok(results);
        }


        [HttpGet]
        [Route("GetExamsByClassId")]
        public IActionResult GetExamsByClassId(int classId)
        {
            var exams = rr.GetExamsByClassId(classId);
            return Ok(exams);
        }

        // Get Students by ClassId
        [HttpGet]
        [Route("GetStudentsByClassId")]
        public IActionResult GetStudentsByClassId(int classId)
        {
            var students = rr.GetStudentsByClassId(classId);
            return Ok(students);
        }

        // Get Subjects by ClassId
        [HttpGet]
        [Route("GetSubjectsByClassId")]
        public IActionResult GetSubjectsByClassId(int classId)
        {
            var subjects = rr.GetSubjectsByClassId(classId);
            return Ok(subjects);
        }


        [HttpGet("GetAllClasses")]
        public IActionResult GetAllClasses()
        {
            var classes = rr.GetAllClasses(); // assumes you're injecting IResultService
            return Ok(classes);
        }
    }
}

