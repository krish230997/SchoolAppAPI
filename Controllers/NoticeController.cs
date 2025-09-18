using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SchoolApi.Models;
using SchoolApi.Repo;

namespace SchoolApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class NoticeController : ControllerBase
    {
        private readonly NoticeRepo nr;

        public NoticeController(NoticeRepo nr)
        {
            this.nr = nr;
        }
        // Add Notice
        [Route("AddNotice")]
        [HttpPost]
        public IActionResult AddUser(Notice n)
        {
            nr.AddNotice(n);
            return Ok("Added Succesfully");
        }
        // Get All Notices
        [Route("GetNotices")]
        [HttpGet]
        public IActionResult GetNotices()
        {
            var notices = nr.GetNotices();
            return Ok(notices);
        }

        // Delete Notice
        [Route("DeleteNotice")]
        [HttpDelete]
        public IActionResult DeleteNotice(int id)
        {
            nr.DeleteNotice(id);
            return Ok("Deleted Succesfully");
        }

        // Get Notice By Id
        [Route("GetNoticeById")]
        [HttpGet]
        public IActionResult GetNoticeById(int id)
        {
            var notice = nr.GetNoticeById(id);
            if (notice != null)
            {
                return Ok(notice);
            }
            return NotFound("Notice Not Found");
        }

        // Update Notice
        [Route("UpdateNotice")]
        [HttpPut]
        public IActionResult UpdateNotice(Notice n)
        {
            nr.UpdateNotice(n);
            return Ok("Updated Succesfully");
        }

        // Search Notice
        [Route("SearchNotice")]
        [HttpGet]
        public IActionResult SearchNoticeApi(string data)
        {
            var notice = nr.SearchNotice(data);
            return Ok(notice);
        }
    }
}
