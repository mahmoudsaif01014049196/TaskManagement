using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TaskManagement.Application.Common.Wrappers;
using TaskManagement.Application.DTOs.Projects;

namespace TaskManagement.Application.Interfaces
{
    public interface IProjectService
    {
        Task<GeneralResponse<List<ProjectDto>>> GetAllAsync();
        Task<GeneralResponse<ProjectDto>> GetByIdAsync(Guid id);
        Task<GeneralResponse<ProjectDto>> CreateAsync(CreateProjectDto dto);
        Task<GeneralResponse<ProjectDto>> UpdateAsync(Guid id, UpdateProjectDto dto);
        Task<GeneralResponse<string>> DeleteAsync(Guid id);
    }
}
