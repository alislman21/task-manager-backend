using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TaskManager.DTOs.RequestDTO;
using TaskManager.Services;

namespace TaskManager.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize] // requires JWT
    public class TasksController : ControllerBase
    {
        private readonly TaskItemService _taskItemService;

        public TasksController(TaskItemService taskItemService)
        {
            _taskItemService = taskItemService;
        }

        // POST: api/tasks
        [HttpPost]
        public async Task<IActionResult> CreateTask([FromBody] ReqTaskDto dto)
        {
            try
            {
                var task = await _taskItemService.CreateTaskItem(dto);
                return Ok(new { message = "Task created successfully", task });
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        // GET: api/tasks/user/5
        [HttpGet("user/{userId}")]
        public async Task<IActionResult> GetAllTasks(int userId)
        {
            try
            {
                var tasks = await _taskItemService.UserTasks(userId);
                return Ok(tasks);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        // GET: api/tasks/5
        [HttpGet("{taskId}")]
        public async Task<IActionResult> GetTask(int taskId)
        {
            try
            {
                var task = await _taskItemService.TaskByIdAsync(taskId);
                if (task == null) return NotFound(new { message = "Task not found" });
                return Ok(task);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        // PUT: api/tasks/update/5
        [HttpPut("update/{taskId}")]
        public async Task<IActionResult> UpdateTask(int taskId, [FromBody] ReqTaskDto dto)
        {
            try
            {
                var task = await _taskItemService.UpdateTask(dto, taskId);
                if (task == null) return NotFound(new { message = "Task not found" });
                return Ok(new { message = "Task updated successfully", task });
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        // DELETE: api/tasks/delete/5
        [HttpDelete("delete/{taskId}")]
        public async Task<IActionResult> DeleteTask(int taskId)
        {
            var deleted = await _taskItemService.DeleteTaskByIdAsync(taskId);

            if (deleted) return Ok(new { message = "Task deleted successfully" });
            return NotFound(new { message = "Task not found" });
        }
    }
}
