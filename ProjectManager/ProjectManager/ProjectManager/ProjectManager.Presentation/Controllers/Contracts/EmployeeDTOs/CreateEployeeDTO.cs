using System.ComponentModel.DataAnnotations;

namespace ProjectManager.ProjectManager.Presentation.Controllers.Contracts
{
    public class CreateEployeeDTO
    {
        [Required]
        [MaxLength(200)]
        public string FirstName { get; set; }

        [Required]
        [MaxLength(200)]
        public string LastName { get; set; }

        [MaxLength(200)]
        public string? MiddleName { get; set; }

        [Required]
        [EmailAddress]
        [MaxLength(200)]
        public string Email { get; set; }
    }
}
