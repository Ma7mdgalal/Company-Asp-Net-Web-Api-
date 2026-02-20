using System.ComponentModel.DataAnnotations;

namespace Shared.DataTransferObjects
{
    public abstract record CompanyForManipulationDto
    {
        [Required(ErrorMessage = "Company name is required")]
        [MaxLength(50, ErrorMessage = "Maximum length for the Name is 50 characters.")]

        public string Name { get; init; }
        [Required(ErrorMessage = "Address is required")]
        [MaxLength(100, ErrorMessage = "Maximum length for the Address is 100 characters.")]
        public string Address { get; init; }
        [Required(ErrorMessage = "Country is required")]
        [MaxLength(50, ErrorMessage = "Maximum length for the Country is 50 characters.")]

        public string Country { get; init; }

        IEnumerable<EmployeeForCreationDto>? Employees { get; init; }
    }
}
