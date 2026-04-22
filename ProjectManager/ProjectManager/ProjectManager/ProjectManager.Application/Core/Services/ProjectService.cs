using ProjectManager.ProjectManager.Application.Core.Models;
using ProjectManager.ProjectManager.Application.Services.Interfaces;
using ProjectManager.ProjectManager.DataAccess.Repositories.Interfaces;
using ProjectManager.ProjectManager.Presentation.Controllers.Contracts.ProjectDTOs;

namespace ProjectManager.ProjectManager.Application.Services
{
    public class ProjectService : IProjectService
    {
        private IProjectsRepository _projectsRepository;
        public ProjectService(IProjectsRepository projectsRepository)
        {
            _projectsRepository = projectsRepository;
        }

        public async Task<List<Project>> GetAllProjectsAsync()
        {
            return await _projectsRepository.GetAsync();
        }

        public async Task<Project> GetProjectAsync(int id)
        {
            return await _projectsRepository.GetByIdAsync(id);
        }

        public async Task<int> CreateProjectAsync(Project project)
        {
            return await _projectsRepository.CreateAsync(project);
        }

        public async Task UpdateProjectAsync(Project project)
        {
            await _projectsRepository.UpdateAsync(project);
        }

        public async Task DeleteProjectAsync(int id)
        {
            await _projectsRepository.DeleteAsync(id);
        }

        public async Task AddEmployeeToProjectAsync(int employeeId, int projectId)
        {
            await _projectsRepository.AddEmployeeAsync(employeeId, projectId);
        }

        public async Task RemoveEmployeeFromProjectAsync(int employeeId, int projectId)
        {
            await _projectsRepository.RemoveEmployeeAsync(employeeId, projectId);
        }

        public async Task<List<Project>> GetAllProjectsAsync(ProjectQueryParams query)
        {
            return await _projectsRepository.GetAsync(query);
        }
    }
}
