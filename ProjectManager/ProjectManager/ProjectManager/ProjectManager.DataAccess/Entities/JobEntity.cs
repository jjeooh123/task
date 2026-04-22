using ProjectManager.DataAccess.Entities;
using ProjectManager.ProjectManager.Application.Core.Models;

namespace ProjectManager.ProjectManager.DataAccess.Entities
{
    public class JobEntity
    {
        public int Id { get; set; }
        public string Name { get; set; }

        public int AuthorId { get; set; }
        public EmployeeEntity Author { get; set; }

        public int? AssigneeId { get; set; }
        public EmployeeEntity Assignee { get; set; }

        public JobStatus Status { get; set; }
        public string Commentary { get; set; }
        public int Priority { get; set; }
    }
}
