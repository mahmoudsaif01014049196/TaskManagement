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

        public async Task<IEnumerable<TaskDto>> GetByProjectIdAsync(Guid projectId)
        {
            var tasks = await _taskRepository.GetByProjectIdAsync(projectId);
            return tasks.Select(t => new TaskDto
            {
                Id = t.Id,
                Title = t.Title,
                Description = t.Description,
                Status = t.Status.ToString(),
                Priority = t.Priority.ToString(),
                DueDate = t.DueDate,
                ProjectId = t.ProjectId
            });
        }

        public async Task<TaskDto> CreateAsync(CreateTaskDto dto)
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
            return new TaskDto
            {
                Id = created.Id,
                Title = created.Title,
                Description = created.Description,
                Status = created.Status.ToString(),
                Priority = created.Priority.ToString(),
                DueDate = created.DueDate,
                ProjectId = created.ProjectId 
            };
        }

        public async Task<TaskDto> UpdateStatusAsync(UpdateTaskStatusDto dto)
        {
            var task = await _taskRepository.GetByIdAsync(dto.taskId)
                       ?? throw new Exception("Task not found");
            task.Status = (Domain.Enums.TaskStatus)dto.Status;
            var updated = await _taskRepository.UpdateAsync(task);
            return new TaskDto
            {
                Id = updated.Id,
                Title = updated.Title,
                Description = updated.Description,
                Status = updated.Status.ToString(),
                Priority = updated.Priority.ToString(),
                DueDate = updated.DueDate,
                ProjectId = updated.ProjectId 
            };
        }

        public async Task DeleteAsync(Guid taskId)
        {
            var task = await _taskRepository.GetByIdAsync(taskId)
                       ?? throw new Exception("Task not found");
            await _taskRepository.DeleteAsync(task);
        }
    }
}
