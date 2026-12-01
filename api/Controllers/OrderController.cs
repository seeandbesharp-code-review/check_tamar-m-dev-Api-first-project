using AutoMapper;
using DTOs;
using entiti;
using Microsoft.AspNetCore.Mvc;
using service;

namespace Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class OrderController : ControllerBase
    {
        IOrderService orderService;
        IMapper mapper;
        public OrderController(IOrderService orderService, IMapper mapper)
        {
            this.orderService = orderService;
            this.mapper = mapper;
        }
        // GET api/<OrderController>/5
        [HttpGet("{id}")]
        public async Task<ActionResult<DtoOrderPresentation>> Get(int id)
        {
            Order order = await orderService.GetOrderById(id);
            DtoOrderPresentation dtoOrder = mapper.Map<Order, DtoOrderPresentation>(order);
            if (dtoOrder != null)
            {
                return Ok(dtoOrder);
            }
            return NotFound();
        }
        // POST api/<OrderController>
        [HttpPost]
        public async Task<ActionResult<DtoOrderPresentation>> Post([FromBody] DtoOrderForCreate dtoOrder)
        {
            Order order = mapper.Map<DtoOrderForCreate, Order>(dtoOrder);
            Order createOrder = await orderService.CreateOrder(order);
            if (createOrder == null)
                return BadRequest("the order could not be created");
            DtoOrderPresentation dtoOrderPresentation = mapper.Map<Order, DtoOrderPresentation>(createOrder);
            return CreatedAtAction(nameof(Get), new { id = createOrder.Id }, dtoOrderPresentation);
        }
    }
}
