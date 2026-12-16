using Microsoft.AspNetCore.Mvc;
using Zxcvbn;
using Service;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PasswordController : ControllerBase
    {

        IPasswordService service;

        public PasswordController (IPasswordService service)
        {
            this.service = service;
        }
        // POST api/<PasswordController>


        [HttpPost]
        public IActionResult Post([FromBody] string value)
        {
            int s = service.Post(value);
            return Ok(s);
        }

       

        
    }
}
