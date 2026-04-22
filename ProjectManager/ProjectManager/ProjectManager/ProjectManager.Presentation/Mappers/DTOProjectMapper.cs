using ProjectManager.ProjectManager.Application.Core.Models;
using ProjectManager.ProjectManager.Presentation.Controllers.Contracts.ProjectDTOs;

namespace ProjectManager.ProjectManager.Presentation.Mappers
{
    public static class DTOProjectMapper
    {
        public static Project ToDomain(CreateProjectDTO CreateDTO, int id = 0)
        {
            if (CreateDTO == null) return null;

            return new Project
            {
                Id = id,
                Name = CreateDTO.Name,
                CustomerCompany = CreateDTO.CustomerCompany,
                ContractorCompany = CreateDTO.ContractorCompany,
                StartDate = CreateDTO.StartDate,
                EndDate = CreateDTO.EndDate,
                Priority = CreateDTO.Priority,

                ManagerId = CreateDTO.ManagerId,
                EmployeeIds = CreateDTO.EmployeeIds ?? new List<int>()
            };
        }

        public static ResponseProjectDTO ToResponseDTO(Project domain)
        {
            if (domain == null) return null;

            return new ResponseProjectDTO
            {
                Id = domain.Id,
                Name = domain.Name,
                CustomerCompany = domain.CustomerCompany,
                ContractorCompany = domain.ContractorCompany,
                StartDate = domain.StartDate,
                EndDate = domain.EndDate,
                Priority = domain.Priority,

                ManagerId = domain.ManagerId,
                EmployeeIds = domain.EmployeeIds ?? new List<int>()

            };
        }
    }
}
