using System.ComponentModel.DataAnnotations;

namespace EmployeeManagement.MVC.Models
{
    public class Designation
    {
        [Key]
        public int DesignationId { get; set; }

        [Required]
        public string Title { get; set; } = string.Empty;
    }
}
