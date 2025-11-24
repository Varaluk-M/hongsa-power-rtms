using Microsoft.AspNetCore.Mvc;
using Hongsa.Rtms.Api.Models;

namespace Hongsa.Rtms.Api.Controllers;
[ApiController]
[Route("api/[controller]")] //api/user
public class UserCompleteController : ControllerBase
{
    [HttpGet]
        public String GetUser()
        {
            return "Hello User";
        }

    [HttpGet("welcome")]
        public String GetWelcome()
        {
            return "Welcome User";
        }

    [HttpPost]
        public String PostUser()
        {
            return "User Posted";
        }

    [HttpPut]
        public String PutUser()
        {
            return "User Put";
        }
    
    [HttpDelete]
        public String DeleteUser()
        {
            return "User Deleted";
        }
}
        