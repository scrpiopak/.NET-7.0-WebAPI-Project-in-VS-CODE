using Microsoft.AspNetCore.Mvc;

namespace EnterpriseERP.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class HelloController : ControllerBase
    {
        [HttpGet]
        // FOR PLAIN TEXT
        //public IActionResult GetMessage() 
        //{
            //return Ok("Hello from Enterprise ERP API");
        //}
        // FOR JSON
        public IActionResult GetMessage()
        {
            return Ok(new
            {
                message = "Hello from Enterprise ERP API"
            });
        }
    }
}