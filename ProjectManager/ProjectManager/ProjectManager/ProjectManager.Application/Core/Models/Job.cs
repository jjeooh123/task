namespace ProjectManager.ProjectManager.Application.Core.Models
{
    public enum JobStatus
    {
        ToDo,
        InProgress,
        Done
    }

    /// <summary>
    /// anemic model of job (task)
    /// </summary>
    public class Job
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int AuthorId { get; set; }
        public int? AssigneeId { get; set; }
        public JobStatus Status { get; set; }
        public string Commentary { get; set; }
        public int Priority { get; set; }
    }
}
