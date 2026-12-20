using AutoMapper;
using Enitity.Models;
using Microsoft.AspNetCore.Mvc;
using Service;
using DTO;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoryController : ControllerBase
    {

        ICategoryService service;
        IMapper mapper;
        public CategoryController(ICategoryService service ,IMapper mapper)
        {
            this.service = service;
            this.mapper = mapper;
        }
        // GET: api/<CategoryController>
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Product>>> Get()
        {
            IEnumerable<Category> category = await service.Get();
            if (category != null)
            {
                IEnumerable<CategoryDTO> CategoryDTO = mapper.Map<IEnumerable<Category>, IEnumerable<CategoryDTO>>(category);
                return Ok(CategoryDTO);
            }
            else
            return NotFound();
        }

        // GET api/<CategoryController>/5
        [HttpGet("{id}")]
        public string Get(int id)
        {
            return "value";
        }

        // POST api/<CategoryController>
        [HttpPost]
        public void Post([FromBody] string value)
        {
        }

        // PUT api/<CategoryController>/5
        [HttpPut("{id}")]
        public void Put(int id, [FromBody] string value)
        {
        }

        // DELETE api/<CategoryController>/5
        [HttpDelete("{id}")]
        public void Delete(int id)
        {
        }
    }
}
