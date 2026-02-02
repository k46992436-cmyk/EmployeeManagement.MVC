using EmployeeManagement.MVC.Models;
using EmployeeManagement.MVC.Services.Interfaces;
using System.Collections.Generic;

namespace EmployeeManagement.MVC.Services
{
    public interface IEmployeeService : IBaseService<Employee>
    {
        IEnumerable<Designation> GetDesignations();
    }
}
