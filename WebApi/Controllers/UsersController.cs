using Microsoft.AspNetCore.Mvc;
using System.Text.Json;
using Service;
using Repository;
using Enitity.Models;
using Enitity;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace WebApi.Controllers

{

    
    
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController : ControllerBase
    
    {

        private readonly ILogger<UsersController> _logger;




        IUserService service;
        public UsersController(IUserService service , ILogger<UsersController> logger)
        {
            this.service = service;
            _logger = logger;

            _logger.LogInformation($"someone open the application");

        }
        static string filePath = "users.txt";

        // GET: api/<UsersController>
        [HttpGet]
        public IEnumerable<string> Get()
        {
            return new string[] { "Zehavi", "Rivka" };
        }

        // GET api/<UsersController>/5
        [HttpGet("{id}")]
        public async Task< ActionResult< User >> Get(int id)
        {
            User user =await service.Get(id);    
            if(user==null)
                return NoContent();

            return Ok(user);
         
           
           
        }
        
        // POST api/<UsersController>
        [HttpPost]
        public async Task<ActionResult<User>> Post([FromBody] User user)
        {
            _logger.LogInformation($"new user sign in by name -{user.FirstName} password :{user.Password}");


          await service.Post(user);
            return CreatedAtAction(nameof(Get), new { id = user.Id }, user);
        }

        [HttpPost("Login")]
        public async Task<ActionResult<User>> Post([FromBody] LoginUser luser)
        {

            User user = await service.Post(luser);
            if (user == null)
                return NoContent();

            return Ok(user);



        }

        // PUT api/<UsersController>/5
        [HttpPut("{id}")]
        public async Task Put(int id ,[FromBody] User userToUpdate)
        {
           await service.Put(id, userToUpdate);  
        }

        // DELETE api/<UsersController>/5
        [HttpDelete("{id}")]
        public void Delete(int id)
        {
        }
    }
}
