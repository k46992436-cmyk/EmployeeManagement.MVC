using EmployeeManagement.MVC.Data;
using EmployeeManagement.MVC.Models;
using EmployeeManagement.MVC.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace EmployeeManagement.MVC.Controllers
{
    [Authorize]
    public class EmployeesController : Controller
    {
        private readonly IEmployeeService _employeeService;
        private readonly ApplicationDbContext _context;

        public EmployeesController(
            IEmployeeService employeeService,
            ApplicationDbContext context)
        {
            _employeeService = employeeService;
            _context = context;
        }

        // 🔹 Anyone logged-in can view
        public IActionResult Index()
        {
            var employees = _context.Employees
                .Include(e => e.Designation)
                .Include(e => e.Department) // Department include
                .ToList();

            return View(employees);
        }

        public IActionResult Details(int id)
        {
            var employee = _context.Employees
                .Include(e => e.Designation)
                .Include(e => e.Department) // Department include
                .FirstOrDefault(e => e.EmployeeId == id);

            if (employee == null) return NotFound();

            return View(employee);
        }

        // 🔹 ADMIN ONLY
        [Authorize(Roles = "Admin")]
        public IActionResult Create()
        {
            LoadDesignations();
            LoadDepartments(); // Department dropdown
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public IActionResult Create(Employee employee)
        {
            if (!ModelState.IsValid)
            {
                LoadDesignations(employee.DesignationId);
                LoadDepartments(employee.DepartmentId);
                return View(employee);
            }

            _employeeService.Create(employee);
            return RedirectToAction(nameof(Index));
        }

        // 🔹 ADMIN ONLY
        [Authorize(Roles = "Admin")]
        public IActionResult Edit(int id)
        {
            var employee = _employeeService.GetById(id);
            if (employee == null) return NotFound();

            LoadDesignations(employee.DesignationId);
            LoadDepartments(employee.DepartmentId);
            return View(employee);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public IActionResult Edit(Employee employee)
        {
            if (!ModelState.IsValid)
            {
                LoadDesignations(employee.DesignationId);
                LoadDepartments(employee.DepartmentId);
                return View(employee);
            }

            _employeeService.Update(employee);
            return RedirectToAction(nameof(Index));
        }

        // 🔹 ADMIN ONLY
        [Authorize(Roles = "Admin")]
        public IActionResult Delete(int id)
        {
            var employee = _context.Employees
                .Include(e => e.Designation)
                .Include(e => e.Department) // Department include
                .FirstOrDefault(e => e.EmployeeId == id);

            if (employee == null) return NotFound();

            return View(employee);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public IActionResult DeleteConfirmed(int id)
        {
            _employeeService.Delete(id);
            return RedirectToAction(nameof(Index));
        }

        // Helper methods
        private void LoadDesignations(int? selectedId = null)
        {
            ViewBag.Designations = new SelectList(
                _context.Designations.ToList(),
                "DesignationId",
                "Title",
                selectedId
            );
        }

        private void LoadDepartments(int? selectedId = null)
        {
            ViewBag.Departments = new SelectList(
                _context.Departments.ToList(),
                "DepartmentId",
                "Name",
                selectedId
            );
        }
    }
}
