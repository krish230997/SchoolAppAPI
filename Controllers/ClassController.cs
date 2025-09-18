using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SchoolApi.Models;
using SchoolManagementSystem.Repo;

namespace SchoolApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ClassController : ControllerBase
    {
        private readonly ClassRepo Cr;

        public ClassController(ClassRepo cr)
        {
            this.Cr = cr;
        }

        [Route("AddClass")]
        [HttpPost]
        public IActionResult AddClass(Class c)
        { 
            var message = Cr.AddClass(c);
            return Ok(message);
        }

        [Route("fecthClass")]
        [HttpGet]
        public IActionResult fecthClass()
        {
            var data = Cr.getClass();
            return Ok(data);
        }

        [HttpDelete]
        [Route("DeleteClass")]
        public IActionResult DeleteClass(int classId)
        {
            Cr.DeleteClass(classId);
            return Ok("Deleted Succesfully");
        }

        [Route("UpdateClass")]
        [HttpPut]
        public IActionResult UpdateClass( Class c)
        {
            Cr.UpdateClass(c);
            return Ok("Updated Succesfully");
        }

        [HttpGet]
        [Route("FindById")]
        public IActionResult FindById(int id)
        {
            var data = Cr.findById(id);
            return Ok(data);
        }





    }
}
