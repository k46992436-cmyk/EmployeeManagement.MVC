using EmployeeManagement.MVC.Data;
using EmployeeManagement.MVC.Models;
using EmployeeManagement.MVC.Services.Base;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;

namespace EmployeeManagement.MVC.Services
{
    public class EmployeeService : BaseService<Employee>, IEmployeeService
    {
        private readonly ApplicationDbContext _context;

        public EmployeeService(ApplicationDbContext context) : base(context)
        {
            _context = context;
        }

        public IEnumerable<Designation> GetDesignations()
        {
            return _context.Designations.ToList();
        }
    }
}
