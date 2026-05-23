using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using TaskManagement.Application.Common.Wrappers;
using TaskManagement.Application.DTOs.Projects;
using TaskManagement.Application.Interfaces;

namespace TaskManagement.API.Controllers
{
    [ApiController]
    [ApiVersion("1.0")]
    [Route("api/v{version:apiVersion}/[controller]")]
    public class ProjectsController : ControllerBase
    {
        private readonly IProjectService _projectService;
        public ProjectsController(IProjectService projectService)
        {
                _projectService = projectService;   
        }


        [HttpGet("GetAllProjects")]
        public async Task<GeneralResponse<List<ProjectDto>>> GetAllProjects()
        {
            return await _projectService.GetAllAsync();
        }

        [HttpGet("GetProjectById")]
        public async Task<GeneralResponse<ProjectDto>> GetById(Guid id)
        {
            return await _projectService.GetByIdAsync(id);
        }

        [HttpPost("CreateProject")]
        public async Task<GeneralResponse<ProjectDto>> Create([FromBody] CreateProjectDto dto)
        {
            return await _projectService.CreateAsync(dto);
        }

        [HttpPut("UpdateProject")]
        public async Task<GeneralResponse<ProjectDto>> Update(Guid id, [FromBody] UpdateProjectDto dto)
        {
            return await _projectService.UpdateAsync(id, dto);
        }

        [HttpDelete("DeleteProject")]
        public async Task<GeneralResponse<string>> Delete(Guid id)
        {
            return await _projectService.DeleteAsync(id);
        }

    }
}
