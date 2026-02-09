using System.ComponentModel.DataAnnotations;

namespace EmployeeManagement.MVC.Models
{
    public class Department
    {
        public int DepartmentId { get; set; }

        [Required]
        public string Name { get; set; }
    }
}
