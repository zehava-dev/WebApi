using Enitity.Models;
using Microsoft.AspNetCore.Mvc;
using Service;
using DTO;
using AutoMapper;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrderController : ControllerBase
    {
        IOrderService service;
        IMapper mapper;
        public OrderController(IOrderService service, IMapper mapper)
        {
            this.mapper=mapper;
            this.service = service;
        }
        // GET: api/<OrderController>
        [HttpGet]
        public IEnumerable<string> Get()
        {
            return new string[] { "value1", "value2" };
        }

        // GET api/<OrderController>/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Order>> Get(int id)
        {
            Order order = await service.Get(id);
            OrderResDTO orderR =mapper.Map<Order,OrderResDTO>(order);
            if (orderR == null)
                return NoContent();

            return Ok(orderR);



        }

        // POST api/<OrderController>
        [HttpPost]
        public async Task<ActionResult<Order>> Post(OrderReqDTO orderReqDTO )
        {
            Order order = mapper.Map<OrderReqDTO, Order>(orderReqDTO);
            await service.Post(order);
            OrderResDTO orderResDTO = mapper.Map<Order, OrderResDTO>(order);

            return CreatedAtAction(nameof(Get), new { id = orderResDTO.Id }, orderResDTO);
        }
        // PUT api/<OrderController>/5
        [HttpPut("{id}")]
        public void Put(int id, [FromBody] string value)
        {
        }

        // DELETE api/<OrderController>/5
        [HttpDelete("{id}")]
        public void Delete(int id)
        {
        }
    }
}
