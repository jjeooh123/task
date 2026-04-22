using ProjectManager.ProjectManager.Application.Core.Models;
using ProjectManager.ProjectManager.Presentation.Controllers.Contracts.ProjectDTOs;

namespace ProjectManager.ProjectManager.Application.Services.Interfaces
{
    public interface IProjectService
    {
        Task AddEmployeeToProjectAsync(int employeeId, int projectId);
        Task<int> CreateProjectAsync(Project project);
        Task DeleteProjectAsync(int id);
        Task<List<Project>> GetAllProjectsAsync();
        Task<Project> GetProjectAsync(int id);
        Task RemoveEmployeeFromProjectAsync(int employeeId, int projectId);
        Task UpdateProjectAsync(Project project);
        Task<List<Project>> GetAllProjectsAsync(ProjectQueryParams query);
    }
}
