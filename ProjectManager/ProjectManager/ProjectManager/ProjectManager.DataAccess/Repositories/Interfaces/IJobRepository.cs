using ProjectManager.ProjectManager.Application.Core.Models;

namespace ProjectManager.ProjectManager.DataAccess.Repositories
{
    public interface IJobRepository
    {
        Task<int> CreateAsync(Job job);
        Task DeleteAsync(int id);
        Task<List<Job>> GetAsync();
        Task<Job> GetByIdAsync(int id);
        Task UpdateAsync(Job job);
    }
}