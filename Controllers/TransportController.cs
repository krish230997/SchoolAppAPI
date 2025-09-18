//using Microsoft.AspNetCore.Mvc;
//using SchoolApi.Models;
//using SchoolApi.Repo;
//using SchoolApi.Service;

//namespace SchoolApi.Controllers
//{
//    [Route("api/[controller]")]
//    [ApiController]
//    public class TransportController : ControllerBase
//    {
//        private readonly TransportRepo ts;
//        private readonly Staff ss;
//        private readonly UserRepo us;

//        public TransportController(TransportRepo ts, StaffRepo ss, UserRepo us)
//        {
//            this.ts = ts;
//            this.ss = (Staff?)ss;
//            this.us = us;
//        }

//        [Route("AddTransport")]
//        [HttpPost]
//        public IActionResult AddTransport(Transport transport)
//        {
//            var message = ts.AddTransport(transport);
//            return Ok(message);
//        }

//        [Route("GetAllTransport")]
//        [HttpGet]
//        public IActionResult GetAllTransport()
//        {
//            var transports = ts.GetAllTransport();
//            return Ok(transports);
//        }

//        [Route("UpdateTransport")]
//        [HttpPost]
//        public IActionResult UpdateTransport(Transport transport)
//        {
//            ts.UpdateTransport(transport);
//            return Ok("Transport updated successfully.");
//        }

//        [Route("DeleteTransport")]
//        [HttpDelete]
//        public IActionResult DeleteTransport(int id)
//        {
//            ts.DeleteTransport(id);
//            return Ok("Transport deleted successfully.");
//        }


//    }
//}

using Microsoft.AspNetCore.Mvc;
using SchoolApi.Models;
using SchoolApi.Repo;
using SchoolApi.Service;
using System.Linq;

namespace SchoolApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TransportController : ControllerBase
    {
        private readonly TransportRepo ts;
        private readonly StaffRepo ss;
        private readonly UserRepo us;

        public TransportController(TransportRepo ts, StaffRepo ss, UserRepo us)
        {
            this.ts = ts;
            this.ss = ss;
            this.us = us;
        }

        [HttpPost("AddTransport")]
        public IActionResult AddTransport(Transport transport)
        {
            var message = ts.AddTransport(transport);
            return Ok(message);
        }

        [HttpGet("GetAllTransport")]
        public IActionResult GetAllTransport()
        {
            var transports = ts.GetAllTransport();
            return Ok(transports);
        }

        [HttpPost("UpdateTransport")]
        public IActionResult UpdateTransport(Transport transport)
        {
            ts.UpdateTransport(transport);
            return Ok("Transport updated successfully.");
        }

        [HttpDelete("DeleteTransport")]
        public IActionResult DeleteTransport(int id)
        {
            ts.DeleteTransport(id);
            return Ok("Transport deleted successfully.");
        }

        // [HttpGet("GetTransportDropdownData")]
        // public IActionResult GetTransportDropdownData()
        // {
        //     var drivers = ss.GetDrivers()
        //                     .Where(d => d.StaffPosition == "Driver" && d.user != null && d.user.Role == "Staff")
        //                     .Select(d => new { d.StaffName })
        //                     .ToList();

        //     var dropLocations = us.GetAllUsers()
        //                           .Where(u => u.Role == "Student" && !string.IsNullOrEmpty(u.Address))
        //                           .Select(u => new { Address = u.Address })
        //                           .Distinct()
        //                           .ToList();

        //     return Ok(new { Drivers = drivers, DropLocations = dropLocations });
        // }
    }
}

