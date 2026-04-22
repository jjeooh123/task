using System.ComponentModel.DataAnnotations;

namespace ProjectManager.ProjectManager.Presentation.Controllers.Contracts
{
    public class CreateProjectDTO : IValidatableObject
    {
        [Required]
        [MaxLength(200)]
        public string Name { get; set; }

        [Required]
        [MaxLength(200)]
        public string CustomerCompany { get; set; }

        [Required]
        [MaxLength(200)]
        public string ContractorCompany { get; set; }

        [Required]
        [Range(0, int.MaxValue)]
        public int ManagerId { get; set; }

        [Required]
        public List<int> EmployeeIds { get; set; }

        [Required]
        public DateTime StartDate { get; set; }

        [Required]
        public DateTime EndDate { get; set; }

        [Required]
        [Range(0, int.MaxValue)]
        public int Priority { get; set; }

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            if (EndDate <= StartDate)
            {
                yield return new ValidationResult("End time must be after start time.",
                    new[] { nameof(EndDate) }
                );
            }
            if (EmployeeIds.Any(id => id < 0))
            {
                yield return new ValidationResult(
                    "EmployeeIds must be positive",
                    new[] { nameof(EmployeeIds) });
            }
        }
    }
}
