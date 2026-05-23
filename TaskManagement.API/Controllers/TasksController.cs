using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using TaskManagement.Application.Common.Wrappers;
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
        public async Task<GeneralResponse<List<TaskDto>>> GetByProject(Guid projectId)
        {
            return await _taskService.GetByProjectIdAsync(projectId);
        }

        [HttpPost]
        public async Task<GeneralResponse<TaskDto>> Create([FromBody] CreateTaskDto dto)
        {
            return await _taskService.CreateAsync(dto);
        }

        [HttpPut("UpdateStatus")]
        public async Task<GeneralResponse<TaskDto>> UpdateStatus([FromBody] UpdateTaskStatusDto dto)
        {
            return await _taskService.UpdateStatusAsync(dto);
        }

        [HttpDelete("DeleteTask")]
        public async Task<GeneralResponse<string>> Delete(Guid taskId)
        {
            return await _taskService.DeleteAsync(taskId);
        }

    }
}
