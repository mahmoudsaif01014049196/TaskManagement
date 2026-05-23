using TaskManagement.Application.Common.Wrappers;
using TaskManagement.Application.DTOs.Tasks;
using TaskManagement.Application.Interfaces;
using TaskManagement.Domain.Entities;
using TaskManagement.Domain.Interfaces;

namespace TaskManagement.Infrastructure.Services
{
    public class TaskService : ITaskService
    {
        private readonly ITaskRepository _taskRepository;
        public TaskService(ITaskRepository taskRepository)
        {
                _taskRepository = taskRepository;   
        }

        public async Task<GeneralResponse<List<TaskDto>>> GetByProjectIdAsync(Guid projectId)
        {
            var tasks = await _taskRepository.GetByProjectIdAsync(projectId);
            var result = tasks.Select(t => new TaskDto
            {
                Id = t.Id,
                Title = t.Title,
                Description = t.Description,
                Status = t.Status.ToString(),
                Priority = t.Priority.ToString(),
                DueDate = t.DueDate,
                ProjectId = t.ProjectId
            }).ToList();

            if (result.Any())
                return new GeneralResponse<List<TaskDto>>(result, "Data retrieved successfully", true);
            return new GeneralResponse<List<TaskDto>>(new List<TaskDto>(), "No data found", false);
        }
        public async Task<GeneralResponse<TaskDto>> CreateAsync(CreateTaskDto dto)
        {
            var task = new ProjectTask
            {
                Title = dto.Title,
                Description = dto.Description,
                Priority = dto.Priority,
                DueDate = dto.DueDate,
                ProjectId = dto.ProjectId
            };
            var created = await _taskRepository.CreateAsync(task);
            return new GeneralResponse<TaskDto>(new TaskDto
            {
                Id = created.Id,
                Title = created.Title,
                Description = created.Description,
                Status = created.Status.ToString(),
                Priority = created.Priority.ToString(),
                DueDate = created.DueDate,
                ProjectId = created.ProjectId
            }, "Task created successfully", true);
        }
        public async Task<GeneralResponse<TaskDto>> UpdateStatusAsync(UpdateTaskStatusDto dto)
        {
            var task = await _taskRepository.GetByIdAsync(dto.taskId);
            if (task == null)
                return new GeneralResponse<TaskDto>("Task not found", false);

            task.Status = (TaskManagement.Domain.Enums.TaskStatus)dto.Status;
            var updated = await _taskRepository.UpdateAsync(task);
            return new GeneralResponse<TaskDto>(new TaskDto
            {
                Id = updated.Id,
                Title = updated.Title,
                Description = updated.Description,
                Status = updated.Status.ToString(),
                Priority = updated.Priority.ToString(),
                DueDate = updated.DueDate,
                ProjectId = updated.ProjectId
            }, "Task status updated successfully", true);
        }
        public async Task<GeneralResponse<string>> DeleteAsync(Guid taskId)
        {
            var task = await _taskRepository.GetByIdAsync(taskId);
            if (task == null)
                return new GeneralResponse<string>("Task not found", false);

            await _taskRepository.DeleteAsync(task);
            return new GeneralResponse<string>("Task deleted successfully", true);
        }
    }
}
