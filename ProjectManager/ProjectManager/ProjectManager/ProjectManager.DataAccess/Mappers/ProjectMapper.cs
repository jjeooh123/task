using ProjectManager.DataAccess.Entities;
using ProjectManager.ProjectManager.Application.Core.Models;

namespace ProjectManager.ProjectManager.DataAccess.Mappers
{
    public static class ProjectMapper
    {
        public static Project ToDomain(ProjectEntity entity)
        {
            if (entity == null) return null;

            return new Project
            {
                Id = entity.Id,
                Name = entity.Name,
                CustomerCompany = entity.CustomerCompany,
                ContractorCompany = entity.ContractorCompany,
                StartDate = entity.StartDate,
                EndDate = entity.EndDate,
                Priority = entity.Priority,

                ManagerId = entity.ManagerId,
                EmployeeIds = entity.employeeEntities.Select(x => x.Id).ToList(),
            };
        }

        public static ProjectEntity ToEntity(Project domain)
        {
            if (domain == null) return null;

            return new ProjectEntity
            {
                Id = domain.Id,
                Name = domain.Name,
                CustomerCompany = domain.CustomerCompany,
                ContractorCompany = domain.ContractorCompany,
                StartDate = domain.StartDate,
                EndDate = domain.EndDate,
                Priority = domain.Priority,

                ManagerId = domain.ManagerId,
            };
        }
    }
}
