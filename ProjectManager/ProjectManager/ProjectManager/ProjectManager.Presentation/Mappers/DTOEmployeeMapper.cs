using ProjectManager.ProjectManager.Application.Core.Models;
using ProjectManager.ProjectManager.Presentation.Controllers.Contracts.EmployeeDTOs;

namespace ProjectManager.ProjectManager.Presentation.Mappers
{
    public static class DTOEmployeeMapper
    {
        public static Employee ToDomain(CreateEployeeDTO createDTO, int id = 0)
        {
            if (createDTO == null) return null;
            return new Employee
            {
                Id = id,
                FirstName = createDTO.FirstName,
                LastName = createDTO.LastName,
                MiddleName = createDTO.MiddleName,
                Email = createDTO.Email
            };
        }

        public static ResponseEmployeeDTO ToResponseDTO(Employee domain)
        {
            if (domain == null) return null;
            return new ResponseEmployeeDTO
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
