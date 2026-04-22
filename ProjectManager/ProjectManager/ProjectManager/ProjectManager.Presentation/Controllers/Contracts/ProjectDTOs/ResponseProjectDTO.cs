namespace ProjectManager.ProjectManager.Presentation.Controllers.Contracts
{
    public class ResponseProjectDTO
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string CustomerCompany { get; set; }
        public string ContractorCompany { get; set; }
        public int ManagerId { get; set; }
        public List<int> EmployeeIds { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public int Priority { get; set; }
    }
}
