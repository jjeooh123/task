using ProjectManager.ProjectManager.Application.Core.Models;

namespace ProjectManager.ProjectManager.Application.Core.Services.Interfaces
{
    public interface IJobService
    {
        Task<int> CreateJobAsync(Job job);
        Task DeleteJob(int id);
        Task<List<Job>> GetAllJobsAsync();
        Task<Job> GetJobById(int id);
        Task UpdateJob(Job job);
    }
}