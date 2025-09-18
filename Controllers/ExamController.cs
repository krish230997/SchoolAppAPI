using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SchoolApi.Models;
using SchoolApi.Repo;
using SchoolApi.Service;

namespace SchoolApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ExamController : ControllerBase
    {

        private readonly ExamRepo er;

        public ExamController(ExamRepo er)
        {
            this.er = er;
        }

        [Route("AddExam")]
        [HttpPost]
        public IActionResult AddExam( Exam exam)
        {
           
            er.AddExam(exam);
            return Ok("Added Successfully");
        }

        [Route("GetExams")]
        [HttpGet]
        public IActionResult GetExams()
        {
            var exams = er.GetExams();
            return Ok(exams);
        }

        [Route("DeleteExam")]
        [HttpDelete]
        public IActionResult DeleteExam(int id)
        {
            er.DeleteExam(id);
            return Ok("Deleted Successfully");
        }

        [Route("GetExamById")]
        [HttpGet]
        public IActionResult GetExamById(int id)
        {
            var exam = er.GetExamById(id);
            if (exam != null)
                return Ok(exam);
            return NotFound("Exam Not Found");
        }

        [Route("UpdateExam")]
        [HttpPut]
        public IActionResult UpdateExam(Exam exam)
        {
            er.UpdateExam(exam);
            return Ok("Updated Successfully");
        }

        [Route("SearchExam")]
        [HttpGet]
        public IActionResult SearchExam(string data)
        {
            var result = er.SearchExam(data);
            return Ok(result);
        }

        [HttpGet]
        [Route("GetAllClasses")]
        public IActionResult GetAllClasses()
        {
            var classes = er.GetAllClasses();
            return Ok(classes);
        }
    }
}

