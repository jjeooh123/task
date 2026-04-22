using ProjectManager.ProjectManager.Application.Core.Models;
using ProjectManager.ProjectManager.Presentation.Controllers.Contracts;
using ProjectManager.ProjectManager.Presentation.Controllers.Contracts.JobDTOs;

namespace ProjectManager.ProjectManager.Presentation.Mappers
{
    public class DTOJobMapper
    {
        public static Job ToDomain(CreateJobDTO createDTO, int id = 0)
        {
            if (createDTO == null) return null;
            return new Job
            {
                Id = id,
                AuthorId = createDTO.AuthorId,
                AssigneeId = createDTO.AssigneeId,
                Name = createDTO.Name,
                Status = createDTO.Status,
                Commentary = createDTO.Commentary,
                Priority = createDTO.Priority
            };
        }

        public static ResponseJobDTO ToResponseDTO(Job domain)
        {
            if (domain == null) return null;
            return new ResponseJobDTO
            {
                Id = domain.Id,
                AuthorId = domain.AuthorId,
                AssigneeId = domain.AssigneeId,
                Name = domain.Name,
                Status = domain.Status,
                Commentary = domain.Commentary,
                Priority = domain.Priority
            };
        }
    }
}
