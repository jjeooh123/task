using Microsoft.EntityFrameworkCore;
using ProjectManager.DataAccess;
using ProjectManager.ProjectManager.Application.Core.Models;
using ProjectManager.ProjectManager.DataAccess.Mappers;
using ProjectManager.ProjectManager.DataAccess.Repositories.Interfaces;

namespace ProjectManager.ProjectManager.DataAccess.Repositories
{
    public class JobsRepository : IJobsRepository
    {
        private ProjectManagerDbContext _context;

        public JobsRepository(ProjectManagerDbContext context)
        {
            _context = context;
        }

        public async Task<List<Job>> GetAsync()
        {
            var jobsEntity = await _context.Jobs
                .AsNoTracking()
                .ToListAsync();
            return jobsEntity.Select(x => JobMapper.ToDomain(x)).ToList();
        }

        public async Task<Job> GetByIdAsync(int id)
        {
            var jobEntity = await _context.Jobs
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id == id);
            if (jobEntity == null)
                throw new KeyNotFoundException($"job {id} not found");
            return JobMapper.ToDomain(jobEntity);
        }

        public async Task<int> CreateAsync(Job job)
        {
            var jobEntity = JobMapper.ToEntity(job);
            jobEntity.AuthorId = job.AuthorId;
            jobEntity.AssigneeId = job.AssigneeId;
            try
            {
                await _context.Jobs.AddAsync(jobEntity);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException ex)
            {
                throw new InvalidOperationException($"exception occurs in CreateAsync", ex); // TODO Rewrite

            }
            return jobEntity.Id;
        }

        public async Task DeleteAsync(int id)
        {
            var affected = await _context.Jobs
                .Where(x => x.Id == id)
                .ExecuteDeleteAsync();

            if (affected == 0)
                throw new KeyNotFoundException($"Job {id} not found");
        }

        public async Task UpdateAsync(Job job)
        {
            int affected = 0;
            try
            {
                affected = await _context.Jobs
                    .Where(x => x.Id == job.Id)
                    .ExecuteUpdateAsync(x => x
                        .SetProperty(p => p.Name, p => job.Name)
                        .SetProperty(p => p.AuthorId, p => job.AuthorId)
                        .SetProperty(p => p.AssigneeId, p => job.AssigneeId)
                        .SetProperty(p => p.Status, p => job.Status)
                        .SetProperty(p => p.Commentary, p => job.Commentary)
                        .SetProperty(p => p.Priority, p => job.Priority));
            }
            catch (DbUpdateException ex)
            {
                throw new InvalidOperationException("DbUpdateException", ex); //TODO rewrite
            }
            catch (Microsoft.Data.Sqlite.SqliteException ex)
            {
                throw new InvalidOperationException("Microsoft.Data.Sqlite.SqliteException", ex); //TODO rewrite
            }

            if (affected == 0)
                throw new KeyNotFoundException($"Job {job.Id} not found");


        }
    }
}
