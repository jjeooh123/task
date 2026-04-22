using ProjectManager.ProjectManager.Application.Core.Models;

namespace ProjectManager.ProjectManager.Presentation.Controllers.Contracts.JobDTOs
{
    public class ResponseJobDTO
    {
        public int Id { get; set; }

        public int AuthorId { get; set; }

        public int? AssigneeId { get; set; }

        public string Name { get; set; }

        public JobStatus Status { get; set; }

        public string Commentary { get; set; }

        public int Priority { get; set; }
    }
}
