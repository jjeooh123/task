using ProjectManager.ProjectManager.Application.Core.Models;
using ProjectManager.ProjectManager.DataAccess.Entities;

namespace ProjectManager.ProjectManager.DataAccess.Mappers
{
    public static class JobMapper
    {
        public static Job ToDomain(JobEntity entity)
        {
            if (entity == null) return null;
            return new Job
            {
                Id = entity.Id,
                Name = entity.Name,
                AuthorId = entity.AuthorId,
                AssigneeId = entity.AssigneeId,
                Status = entity.Status,
                Commentary = entity.Commentary,
                Priority = entity.Priority,
            };
        }

        public static JobEntity ToEntity(Job domain)
        {
            if (domain == null) return null;
            return new JobEntity
            {
                Id = domain.Id,
                Name = domain.Name,
                AuthorId = domain.AuthorId,
                AssigneeId = domain.AssigneeId,
                Status = domain.Status,
                Commentary = domain.Commentary,
                Priority = domain.Priority,
            };
        }
    }
}
