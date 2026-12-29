using System.ComponentModel.DataAnnotations;

namespace Smart_HR__Human_Resource_System__.Models
{
    public class Employee
    {
        public int Id { get; set; }

        [Required, StringLength(100)]
        public string Name { get; set; } = string.Empty;

        [Required, EmailAddress, StringLength(100)]
        public string Email { get; set; } = string.Empty;

        [Phone, StringLength(20)]
        public string? Phone { get; set; }

        [DataType(DataType.Date)]
        public DateTime JoiningDate { get; set; }

        public int DepartmentId { get; set; }
        public Department? Department { get; set; }
    }
}
