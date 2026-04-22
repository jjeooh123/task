using ProjectManager.ProjectManager.Application.Core.Models;

namespace ProjectManager.ProjectManager.DataAccess.Repositories.Interfaces
{
    public interface IJobsRepository
    {
        Task<int> CreateAsync(Job job);
        Task DeleteAsync(int id);
        Task<List<Job>> GetAsync();
        Task<Job> GetByIdAsync(int id);
        Task UpdateAsync(Job job);
    }
}