using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Smart_HR__Human_Resource_System__.ViewModels
{
    public class EmployeeFormViewModel
    {
        public int Id { get; set; }

        [Required, StringLength(100)]
        public string Name { get; set; } = string.Empty;

        [Required, EmailAddress, StringLength(100)]
        public string Email { get; set; } = string.Empty;

        [Phone, StringLength(20)]
        public string? Phone { get; set; }

        [DataType(DataType.Date)]
        public DateTime JoiningDate { get; set; } = DateTime.Today;

        [Range(1, int.MaxValue, ErrorMessage = "Select a department")]
        public int DepartmentId { get; set; }

        public List<SelectListItem> Departments { get; set; } = new();
    }
}
