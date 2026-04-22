using ProjectManager.ProjectManager.Application.Core.Models;
using ProjectManager.ProjectManager.Presentation.Controllers.Contracts.ProjectDTOs;

namespace ProjectManager.ProjectManager.DataAccess.Repositories.Interfaces
{
    public interface IProjectsRepository
    {
        Task AddEmployeeAsync(int employeeId, int projectId);
        Task<int> CreateAsync(Project project);
        Task DeleteAsync(int id);
        Task<List<Project>> GetAsync();
        Task<Project> GetByIdAsync(int id);
        Task RemoveEmployeeAsync(int employeeId, int projectId);
        Task UpdateAsync(Project project);
        Task<List<Project>> GetAsync(ProjectQueryParams query);
    }
}
