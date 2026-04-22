using Microsoft.AspNetCore.Mvc;
using ProjectManager.ProjectManager.Application.Core.Models;
using ProjectManager.ProjectManager.Application.Services.Interfaces;
using ProjectManager.ProjectManager.Presentation.Controllers.Contracts.ProjectDTOs;
using ProjectManager.ProjectManager.Presentation.Mappers;

namespace ProjectManager.ProjectManager.Presentation.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class ProjectsController : ControllerBase
    {
        private readonly IProjectService _projectService;
        public ProjectsController(IProjectService projectService)
        {
            _projectService = projectService;
        }

        [HttpGet]
        public async Task<ActionResult<List<ResponseProjectDTO>>> GetProjects([FromQuery] ProjectQueryParams query)
        {
            List<Project> projects;
            if (query.IsEmpty())
            {
                projects = await _projectService.GetAllProjectsAsync();
            }
            else
            {
                projects = await _projectService.GetAllProjectsAsync(query);
            }
            var response = projects.Select(x => DTOProjectMapper.ToResponseDTO(x));
            return Ok(response);

        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<ResponseProjectDTO>> GetProject(int id)
        {
            var project = await _projectService.GetProjectAsync(id);
            var response = DTOProjectMapper.ToResponseDTO(project);
            return Ok(response);
        }

        [HttpPost]
        public async Task<ActionResult<int>> CreateProject([FromBody] CreateProjectDTO request)
        {
            var project = DTOProjectMapper.ToDomain(request);
            var response = await _projectService.CreateProjectAsync(project);
            return Ok(response);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> UpdateProject(int id, [FromBody] CreateProjectDTO request)
        {
            var project = DTOProjectMapper.ToDomain(request, id);
            await _projectService.UpdateProjectAsync(project);
            return Ok();
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteProject(int id)
        {
            await _projectService.DeleteProjectAsync(id);
            return Ok();
        }

        [HttpPost("{projectId:int}/employees/{employeeId:int}")]
        public async Task<IActionResult> AddEmployee(int employeeId, int projectId)
        {
            await _projectService.AddEmployeeToProjectAsync(employeeId, projectId);
            return Ok();
        }

        [HttpDelete("{projectId:int}/employees/{employeeId:int}")]
        public async Task<IActionResult> RemoveEmployee(int employeeId, int projectId)
        {
            await _projectService.RemoveEmployeeFromProjectAsync(employeeId, projectId);
            return Ok();
        }
    }
}
