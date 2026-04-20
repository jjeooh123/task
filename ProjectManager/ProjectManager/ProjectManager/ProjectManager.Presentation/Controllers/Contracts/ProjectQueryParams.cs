namespace ProjectManager.ProjectManager.Presentation.Controllers.Contracts
{
    public class ProjectQueryParams
    {
        public DateTime? StartDateFrom { get; set; }
        public DateTime? StartDateTo { get; set; }

        public int? PriorityMin { get; set; }
        public int? PriorityMax { get; set; }

        public int? ManagerId { get; set; }

        public string SortField { get; set; } = "id";
        public string SortDirection { get; set; } = "asc";

        public bool IsEmpty() =>
            StartDateFrom == null &&
            StartDateTo == null &&
            PriorityMin == null &&
            PriorityMax == null &&
            ManagerId == null;
    }
}


