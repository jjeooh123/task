using ProjectManager.DataAccess.Entities;
using ProjectManager.ProjectManager.Application.Core.Models;

namespace ProjectManager.ProjectManager.DataAccess.Mappers
{
    public static class EmployeeMapper
    {
        public static Employee ToDomain(EmployeeEntity entity)
        {
            if (entity == null) return null;
            return new Employee
            {
                Id = entity.Id,
                FirstName = entity.FirstName,
                LastName = entity.LastName,
                MiddleName = entity.MiddleName,
                Email = entity.Email
            };
        }

        public static EmployeeEntity ToEntity(Employee domain)
        {
            if (domain == null) return null;
            return new EmployeeEntity
            {
                Id = domain.Id,
                FirstName = domain.FirstName,
                LastName = domain.LastName,
                MiddleName = domain.MiddleName,
                Email = domain.Email
            };
        }
    }
}
