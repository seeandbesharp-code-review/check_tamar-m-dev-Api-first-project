using AutoMapper;
using DTOs;
using entiti;
using Microsoft.AspNetCore.Mvc;
using service;
namespace Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController : ControllerBase
    {
        IUserService userService;
        IMapper mapper;
        public UsersController(IUserService userService, IMapper mapper)
        {
            this.userService = userService;
            this.mapper = mapper;
        }

        // GET api/<UsersController>/5
        [HttpGet("{id}")]
        public async Task<ActionResult<DtoUserById>> Get(int id)
        {
            User user = await userService.GetUsersById(id);
            DtoUserById dtoUser = mapper.Map<User, DtoUserById>(user);
            if (dtoUser != null)
            {
                return Ok(dtoUser);
            }
            return NotFound();
        }

        // POST api/<UsersController>
        [HttpPost]
        public async Task<ActionResult<DtoUserById>> Post([FromBody] DtoUserById dtoUser)
        {
            User user = mapper.Map<DtoUserById, User>(dtoUser);
            User createUser = await userService.CreateUser(user);
            if (createUser == null)
                return BadRequest("the password is not strong enough");
            DtoUserById dtoUserById = mapper.Map<User, DtoUserById>(createUser);
            return CreatedAtAction(nameof(Get), new { id = createUser.Id }, dtoUserById);
        }
        [HttpPost("login")]
        public async Task<ActionResult<DtoUser>> Post([FromBody] DtoLoginUser dtoLoginUser)
        {
            User logUser = mapper.Map<DtoLoginUser, User>(dtoLoginUser);
            User user = await userService.LoginUser(logUser);
            DtoUser dtoLogin = mapper.Map<User, DtoUser>(user);
            if (dtoLogin != null)
            {
                return Ok(dtoLogin);
            }
            return NotFound();
        }

        [HttpPut("{id}")]
        public async Task<ActionResult> Put(int id, [FromBody] DtoUserById dtoUser)
        {
            User user = mapper.Map<DtoUser, User>(dtoUser);
            user.Id = id;
            try
            {
                await userService.ChangeUser(user);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
            return NoContent();
        }
    }
}