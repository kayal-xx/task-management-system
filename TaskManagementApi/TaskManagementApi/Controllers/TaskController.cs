using Microsoft.AspNetCore.Mvc;
using TaskManagementApi.DTOs;
using TaskManagementApi.Services;

namespace TaskManagementApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TaskController : ControllerBase
    {
        private readonly ITaskService _taskService;

        public TaskController(ITaskService taskService)
        {
            _taskService = taskService;
        }

        // GET: api/Task
        [HttpGet]
        public IActionResult GetAllTasks()
        {
            var result = _taskService.GetAllTasks();
            return Ok(result);
        }

        // GET: api/Task/5
        [HttpGet("{id}")]
        public IActionResult GetTaskByID(int id)
        {
            var result = _taskService.GetTaskByID(id);
            return Ok(result);
        }

        // POST: api/Task
        [HttpPost]
        public IActionResult AddTask(CreateTaskItemDto dto)
        {
            var result = _taskService.AddTask(dto);
            return Ok(result);
        }

        // PUT: api/Task/5
        [HttpPut("{id}")]
        public IActionResult UpdateTask(int id, CreateTaskItemDto dto)
        {
            var result = _taskService.UpdateTask(id, dto);
            return Ok(result);
        }

        // DELETE: api/Task/5
        [HttpDelete("{id}")]
        public IActionResult DeleteTask(int id)
        {
            var result = _taskService.DeleteTask(id);
            return Ok(result);
        }

        // PUT: api/Task/5/status
        [HttpPut("{id}/status")]
        public IActionResult ChangeStatus(int id, ChangeStatusDto dto)
        {
            var result = _taskService.ChangeStatus(id, dto);
            return Ok(result);
        }
    }
}