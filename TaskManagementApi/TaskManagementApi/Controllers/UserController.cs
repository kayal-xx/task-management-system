using Microsoft.AspNetCore.Mvc;
using TaskManagementApi.DTOs;
using TaskManagementApi.Services;

namespace TaskManagementApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly IUserService _userService;

        public UserController(IUserService userService)
        {
            _userService = userService;
        }

        // GET: api/User
        [HttpGet]
        public IActionResult GetAllUsers()
        {
            var result = _userService.GetAllUsers();
            return Ok(result);
        }

        // GET: api/User/5
        [HttpGet("{id}")]
        public IActionResult GetUserByID(int id)
        {
            var result = _userService.GetUserByID(id);
            return Ok(result);
        }

        // POST: api/User
        [HttpPost]
        public IActionResult AddUser(CreateUserDto dto)
        {
            var result = _userService.AddUser(dto);
            return Ok(result);
        }

        // GET: api/User/5/tasks
        [HttpGet("{id}/tasks")]
        public IActionResult GetUserWithTasks(int id)
        {
            var result = _userService.GetUserWithTasks(id);
            return Ok(result);
        }
    }
}