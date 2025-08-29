using Microsoft.AspNetCore.Mvc;

namespace MyApiApp.Controllers
{
    [ApiController] // this attribute tells ASP.NET Core that this class is an api controller
    [Route("api/[controller]")] // this attribute defines the route for the controller
    public class HelloController : ControllerBase // inherit from ControllerBase to create an API controller
    {
        [HttpGet] // this attribute tells ASP.NET Core that this method responds to HTTP GET requests
        public string GetMessage()
        {
            return "Hello, World! from MyApiApp! written by Iyanu ";
        }
    }
}