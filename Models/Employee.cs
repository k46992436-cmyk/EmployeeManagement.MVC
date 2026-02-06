using EmployeeManagement.MVC.Models;
using System.ComponentModel.DataAnnotations;

namespace EmployeeManagement.MVC.Models
{
    public class Employee
    {
        [Key]
        public int EmployeeId { get; set; }

        [Required]
        public string Name { get; set; } = string.Empty;

        [Required, EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required]
        public decimal Salary { get; set; }

        public string Department { get; set; } = string.Empty;


        [Required]
        public int DesignationId { get; set; }

        public Designation? Designation { get; set; }
    }
}

