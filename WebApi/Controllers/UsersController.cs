using Microsoft.AspNetCore.Mvc;
using System.Text.Json;
using Service;
using Repository;
using Enitity.Models;
using Enitity;
using AutoMapper;
using DTO;


// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace WebApi.Controllers

{

    
    
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController : ControllerBase
    
    {

        private readonly ILogger<UsersController> _logger;


        IMapper mapper;
        IConfiguration configuration;
        IUserService Userservice;
        IPasswordService Passwordservice;
 
        public UsersController(IUserService Userservice, ILogger<UsersController> logger ,IMapper mapper, IPasswordService Passwordservice, IConfiguration configuration)
        {
            this.configuration= configuration; 
            this.Userservice = Userservice;
            _logger = logger;
            this.Passwordservice= Passwordservice;
            _logger.LogInformation($"someone open the application");
            this.mapper=mapper;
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
            User user =await Userservice.Get(id);    
            if(user==null)
                return NoContent();

            UserResDTO userDTO = mapper.Map<User, UserResDTO>(user);

            return Ok(userDTO);
         
           
           
        }
        
        // POST api/<UsersController>
        [HttpPost]
        public async Task<ActionResult<User>> Post([FromBody] UserReqDTO UserReqDTO)
        {
            _logger.LogInformation($"new user sign in by name -{UserReqDTO.FirstName}");

            int StrengthOfPassword = Passwordservice.Post(UserReqDTO.Password);
            if (StrengthOfPassword < configuration.GetValue<int>("PasswordStrong", 3))
                return BadRequest();
            

            User user=mapper.Map<UserReqDTO ,User>(UserReqDTO);

          await Userservice.Post(user);
            UserResDTO userResDTO = mapper.Map<User, UserResDTO>(user);

            return CreatedAtAction(nameof(Get), new { id = userResDTO.Id }, userResDTO);
        }

        [HttpPost("Login")]
        public async Task<ActionResult<User>> Post([FromBody] UserLoginDTO userLoginDTO)
        {


            User user = await Userservice.Post(userLoginDTO);
            UserResDTO userDTO = mapper.Map<User, UserResDTO>(user);
            if (userDTO == null)
                return NoContent();


            return Ok(userDTO);



        }

        // PUT api/<UsersController>/5
        [HttpPut("{id}")]
        public async Task<ActionResult> Put(int id ,[FromBody] UserReqDTO UserReqDTO)
        {
            int StrengthOfPassword = Passwordservice.Post(UserReqDTO.Password);
            if (StrengthOfPassword < configuration.GetValue<int>("PasswordStrong", 3))
                return BadRequest();
            User user = mapper.Map<UserReqDTO, User>(UserReqDTO);
            bool isUpdated = await Userservice.Put(id, user);
            if (!isUpdated)
                return NotFound();

            return Ok();

        }

        // DELETE api/<UsersController>/5
        [HttpDelete("{id}")]
        public void Delete(int id)
        {
        }
    }
}
