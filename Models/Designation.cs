namespace EmployeeManagement.MVC.Models
{
    public class Designation
    {
        public int DesignationId { get; set; }
        public string Name { get; set; } = string.Empty;

        public ICollection<Employee> Employees { get; set; } = new List<Employee>();
    }
}
