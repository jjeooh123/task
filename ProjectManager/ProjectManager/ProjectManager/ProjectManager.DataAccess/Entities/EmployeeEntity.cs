using ProjectManager.ProjectManager.DataAccess.Entities;

namespace ProjectManager.DataAccess.Entities
{
    public class EmployeeEntity
    {
        public int Id { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string? MiddleName { get; set; }
        public string Email { get; set; }

        public ICollection<ProjectEntity> projectEntities { get; set; } = new List<ProjectEntity>();

        public ICollection<JobEntity> AssignedJobs { get; set; } = new List<JobEntity>();
    }
}
