using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SchoolApi.Models;
using SchoolApi.Repo;

namespace SchoolApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly UserRepo Ur;

        public UserController(UserRepo ur)
        {
            this.Ur = ur;
        }

        [Route("AddUser")]
        [HttpPost]
        public IActionResult AddUser(User u)
        {
            u.Password = "123456";
            u.status = "Active";
            u.CreatedAt = DateTime.Now;
            var message = Ur.addUser(u);
            return Ok(message);
        }

        [Route("fecthdata")]
        [HttpGet]
        public IActionResult fecthdata()
        {
            var data = Ur.getUsers();
            return Ok(data);
        }

        [HttpDelete]
        [Route("DeleteUser")]
        public IActionResult DeleteUser(int userId)
        {
            Ur.DeleteUser(userId);
            return Ok("Deleted Succesfully");
        }

        [Route("UpdateUser")]
        [HttpPut]
        public IActionResult UpdateUser(User u)
        {
            Ur.UpdateUser(u);
            return Ok("Updated Succesfully");
        }

        [HttpGet]
        [Route("FindById")]
        public IActionResult FindById(int userId)
        {
            var data = Ur.findById(userId);
            return Ok(data);
        }



    }
}
