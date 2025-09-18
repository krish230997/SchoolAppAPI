using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SchoolApi.Models;
using SchoolApi.Repo;

namespace SchoolApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly AuthRepo ar;

        public AuthController(AuthRepo ar)
        {
            this.ar = ar;
        }

        [Route("login")]
        [HttpPost]
        public IActionResult Login(string email, string password)
        {
            var user = ar.Login(email, password);
            if (user != null)
            {
                return Ok(user);
            }
            else
            {
                return Unauthorized();
            }
        }

    }
}
