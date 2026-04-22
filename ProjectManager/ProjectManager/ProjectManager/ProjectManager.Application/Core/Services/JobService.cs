using ProjectManager.ProjectManager.Application.Core.Models;
using ProjectManager.ProjectManager.Application.Core.Services.Interfaces;
using ProjectManager.ProjectManager.DataAccess.Repositories.Interfaces;

namespace ProjectManager.ProjectManager.Application.Core.Services
{
    public class JobService : IJobService
    {
        private IJobsRepository _jobsRepository;
        public JobService(IJobsRepository jobsRepository)
        {
            _jobsRepository = jobsRepository;
        }

        public async Task<List<Job>> GetAllJobsAsync()
        {
            return await _jobsRepository.GetAsync();
        }

        public async Task<Job> GetJobById(int id)
        {
            return await _jobsRepository.GetByIdAsync(id);
        }

        public async Task DeleteJob(int id)
        {
            await _jobsRepository.DeleteAsync(id);
        }

        public async Task UpdateJob(Job job)
        {
            await _jobsRepository.UpdateAsync(job);
        }

        public async Task<int> CreateJobAsync(Job job)
        {
            return await _jobsRepository.CreateAsync(job);
        }
    }
}
