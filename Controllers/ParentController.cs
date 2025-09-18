using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SchoolApi.Models;
using SchoolApi.Repo;

namespace SchoolApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ParentController : ControllerBase
    {
        private readonly ParentRepo pr;

        public ParentController(ParentRepo pr)
        {
            this.pr = pr;
        }
       
        [Route("FecthParent")]
        [HttpGet]
        public IActionResult FecthParent()
        {
            var data = pr.GetParents();
            return Ok(data);

        }

        [Route("DeleteParent")]
        [HttpDelete]

        public IActionResult DeleteParent(int id)
        {
            pr.DeleteParent(id);
            return Ok("User Deleted Succsfully");
        }


        [Route("UpdateParent")]
        [HttpPut]
        public  IActionResult UpdateParent(Parent p)
        {
            pr.UpdateParent(p);
            return Ok("Update Succesfully");
        }

        [HttpGet]
        [Route("FindById")]
        public IActionResult FindById(int id)
        {
            var data = pr.findByIdParent(id);
            return Ok(data);
        }

    }
}
