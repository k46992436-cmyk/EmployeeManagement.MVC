using EmployeeManagement.MVC.Data;
using EmployeeManagement.MVC.Models;
using EmployeeManagement.MVC.Services.Base;
using EmployeeManagement.MVC.Services.Interfaces;

namespace EmployeeManagement.MVC.Services
{
    public class EmployeeService : BaseService<Employee>, IEmployeeService
    {
        public EmployeeService(ApplicationDbContext context) : base(context)
        {
        }

        // Future Employee-specific methods can go here
    }
}
