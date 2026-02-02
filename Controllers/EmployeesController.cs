using EmployeeManagement.MVC.Models;
using EmployeeManagement.MVC.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using EmployeeManagement.MVC.Data;

namespace EmployeeManagement.MVC.Controllers
{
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

        public IActionResult Index()
        {
            return View(_employeeService.GetAll());
        }

        public IActionResult Details(int id)
        {
            var emp = _employeeService.GetById(id);
            if (emp == null) return NotFound();
            return View(emp);
        }

        // 🔹 UPDATED
        [HttpGet
            ]
        public IActionResult Create()
        {
            ViewBag.Designations = new SelectList(
                _employeeService.GetDesignations(),
                "DesignationId",
                "Name"
            );

            return View();
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Employee employee)
        {
            if (!ModelState.IsValid)
            {
                foreach (var error in ModelState)
                {
                    foreach (var subError in error.Value.Errors)
                    {
                        Console.WriteLine($"{error.Key}: {subError.ErrorMessage}");
                    }
                }

                ViewBag.Designations = new SelectList(
                    _employeeService.GetDesignations(),
                    "DesignationId",
                    "Name"
                );

                return View(employee);
            }

            _employeeService.Create(employee);
            TempData["Success"] = "Employee created successfully!";
            return RedirectToAction(nameof(Index));

        }


        [HttpGet]
        public IActionResult Edit(int id)
        {
            var employee = _employeeService.GetById(id);
            if (employee == null)
                return NotFound();

            ViewBag.Designations = new SelectList(
                _employeeService.GetDesignations(),
                "DesignationId",
                "Name",
                employee.DesignationId
            );

            return View(employee);
        }


        [HttpPost]
        public IActionResult Edit(Employee employee)
        {
            if (ModelState.IsValid)
            {
                _employeeService.Update(employee);
                return RedirectToAction(nameof(Index));
            }
            return View(employee);
        }

        public IActionResult Delete(int id)
        {
            var emp = _employeeService.GetById(id);
            if (emp == null) return NotFound();
            return View(emp);
        }

        [HttpPost, ActionName("Delete")]
        public IActionResult DeleteConfirmed(int id)
        {
            _employeeService.Delete(id);
            return RedirectToAction(nameof(Index));
        }
    }
}
