using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TaskManagement.Application.DTOs.Tasks;

namespace TaskManagement.Application.Interfaces
{
    public interface ITaskService
    {
        Task<IEnumerable<TaskDto>> GetByProjectIdAsync(Guid projectId);
        Task<TaskDto> CreateAsync(CreateTaskDto dto);
        Task<TaskDto> UpdateStatusAsync(UpdateTaskStatusDto dto);
        Task DeleteAsync(Guid taskId);
    }
}
