using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using TaskManagement.Application.DTOs.Tasks;
using TaskManagement.Application.Interfaces;

namespace TaskManagement.API.Controllers
{
    [ApiController]
    [ApiVersion("1.0")]
    [Route("api/v{version:apiVersion}/[controller]")]
    public class TasksController : ControllerBase
    {
        private readonly ITaskService _taskService;
        public TasksController(ITaskService taskService)
        {
                _taskService = taskService;
        }


        [HttpGet]
        public async Task<IActionResult> GetByProject(Guid projectId)
        {
            var result = await _taskService.GetByProjectIdAsync(projectId);
            return Ok(result);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateTaskDto dto)
        {
            var result = await _taskService.CreateAsync(dto);
            return Ok(result);
        }

        [HttpPut("UpdateStatus")]
        public async Task<IActionResult> UpdateStatus([FromBody] UpdateTaskStatusDto dto)
        {
            var result = await _taskService.UpdateStatusAsync(dto);
            return Ok(result);
        }

        [HttpDelete("DeleteTask")]
        public async Task<IActionResult> Delete(Guid taskId)
        {
            await _taskService.DeleteAsync(taskId);
            return NoContent();
        }

    }
}
