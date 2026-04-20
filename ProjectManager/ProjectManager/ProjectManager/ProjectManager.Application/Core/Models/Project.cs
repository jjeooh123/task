namespace ProjectManager.ProjectManager.Application.Core.Models
{
    /// <summary>
    /// anemic model of project
    /// </summary>
    public class Project
    {
        public int Id { get; set; }

        public string Name { get; set; }
        public string CustomerCompany { get; set; }
        public string ContractorCompany { get; set; }

        public int Priority { get; set; }

        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }

        public int ManagerId { get; set; }
        public List<int> EmployeeIds { get; set; }
    }
}
