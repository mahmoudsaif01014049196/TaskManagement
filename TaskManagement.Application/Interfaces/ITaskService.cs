using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TaskManagement.Application.Common.Wrappers;
using TaskManagement.Application.DTOs.Tasks;

namespace TaskManagement.Application.Interfaces
{
    public interface ITaskService
    {
        Task<GeneralResponse<List<TaskDto>>> GetByProjectIdAsync(Guid projectId);
        Task<GeneralResponse<TaskDto>> CreateAsync(CreateTaskDto dto);
        Task<GeneralResponse<TaskDto>> UpdateStatusAsync(UpdateTaskStatusDto dto);
        Task<GeneralResponse<string>> DeleteAsync(Guid taskId);
    }
}
