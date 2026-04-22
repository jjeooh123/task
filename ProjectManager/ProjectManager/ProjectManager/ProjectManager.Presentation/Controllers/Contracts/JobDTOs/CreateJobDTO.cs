using ProjectManager.ProjectManager.Application.Core.Models;
using System.ComponentModel.DataAnnotations;

namespace ProjectManager.ProjectManager.Presentation.Controllers.Contracts.JobDTOs
{
    public class CreateJobDTO
    {
        [Required]
        [Range(0, int.MaxValue)]
        public int AuthorId { get; set; }

        [Required]
        [Range(0, int.MaxValue)]
        public int AssigneeId { get; set; }

        [Required]
        [MaxLength(200)]
        public string Name { get; set; }

        [Required]
        [EnumDataType(typeof(JobStatus))]
        public JobStatus Status { get; set; }

        [Required]
        [MaxLength(200)]
        public string Commentary { get; set; }

        [Required]
        [Range(0, int.MaxValue)]
        public int Priority { get; set; }
    }
}
