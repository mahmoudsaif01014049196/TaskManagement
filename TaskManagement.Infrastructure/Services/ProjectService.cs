using TaskManagement.Application.Common.Wrappers;
using TaskManagement.Application.DTOs.Projects;
using TaskManagement.Application.Interfaces;
using TaskManagement.Domain.Entities;
using TaskManagement.Domain.Interfaces;

namespace TaskManagement.Infrastructure.Services
{
    public class ProjectService : IProjectService
    {
        private readonly IProjectRepository _projectRepository;
        public ProjectService(IProjectRepository projectRepository)
        {
            _projectRepository = projectRepository;
        }

        public async Task<GeneralResponse<List<ProjectDto>>> GetAllAsync()
        {
            var projects = await _projectRepository.GetAllAsync();
            var result = projects.Select(p => new ProjectDto
            {
                Id = p.Id,
                Name = p.Name,
                Description = p.Description,
                CreatedAt = p.CreatedAt
            }).ToList();

            if (result.Any())
                return new GeneralResponse<List<ProjectDto>>(result, "Data retrieved successfully", true);
            return new GeneralResponse<List<ProjectDto>>(new List<ProjectDto>(), "No data found", false);
        }

        public async Task<GeneralResponse<ProjectDto>> GetByIdAsync(Guid id)
        {
            var project = await _projectRepository.GetByIdAsync(id);
            if (project == null)
                return new GeneralResponse<ProjectDto>("Project not found", false);

            return new GeneralResponse<ProjectDto>(new ProjectDto
            {
                Id = project.Id,
                Name = project.Name,
                Description = project.Description,
                CreatedAt = project.CreatedAt
            }, "Data retrieved successfully", true);
        }
        public async Task<GeneralResponse<ProjectDto>> CreateAsync(CreateProjectDto dto)
        {
            var project = new Project
            {
                Name = dto.Name,
                Description = dto.Description
            };
            var created = await _projectRepository.CreateAsync(project);
            return new GeneralResponse<ProjectDto>(new ProjectDto
            {
                Id = created.Id,
                Name = created.Name,
                Description = created.Description,
                CreatedAt = created.CreatedAt
            }, "Project created successfully", true);
        }
        public async Task<GeneralResponse<ProjectDto>> UpdateAsync(Guid id, UpdateProjectDto dto)
        {
            var project = await _projectRepository.GetByIdAsync(id);
            if (project == null)
                return new GeneralResponse<ProjectDto>("Project not found", false);

            project.Name = dto.Name;
            project.Description = dto.Description;
            var updated = await _projectRepository.UpdateAsync(project);

            return new GeneralResponse<ProjectDto>(new ProjectDto
            {
                Id = updated.Id,
                Name = updated.Name,
                Description = updated.Description,
                CreatedAt = updated.CreatedAt
            }, "Project updated successfully", true);
        }
        public async Task<GeneralResponse<string>> DeleteAsync(Guid id)
        {
            var project = await _projectRepository.GetByIdAsync(id);
            if (project == null)
                return new GeneralResponse<string>("Project not found", false);

            await _projectRepository.DeleteAsync(project);
            return new GeneralResponse<string>("Project deleted successfully", true);
        }
    }
}
