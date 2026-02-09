using EmployeeManagement.MVC.Models;
using EmployeeManagement.MVC.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeManagement.MVC.Controllers
{
    [Authorize]
    public class DepartmentsController : Controller
    {
        private readonly DepartmentService _departmentService;

        public DepartmentsController(DepartmentService departmentService)
        {
            _departmentService = departmentService;
        }

        public IActionResult Index()
        {
            var departments = _departmentService.GetAll();
            return View(departments);
        }

        [Authorize(Roles = "Admin")]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public IActionResult Create(Department department)
        {
            if (!ModelState.IsValid)
                return View(department);

            _departmentService.Create(department);
            return RedirectToAction(nameof(Index));
        }

        [Authorize(Roles = "Admin")]
        public IActionResult Edit(int id)
        {
            var dept = _departmentService.GetById(id);
            if (dept == null)
                return NotFound();

            return View(dept);
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public IActionResult Edit(Department department)
        {
            if (!ModelState.IsValid)
                return View(department);

            _departmentService.Update(department);
            return RedirectToAction(nameof(Index));
        }

        [Authorize(Roles = "Admin")]
        public IActionResult Delete(int id)
        {
            var dept = _departmentService.GetById(id);
            if (dept == null)
                return NotFound();

            return View(dept);
        }

        [HttpPost, ActionName("Delete")]
        [Authorize(Roles = "Admin")]
        public IActionResult DeleteConfirmed(int id)
        {
            _departmentService.Delete(id);
            return RedirectToAction(nameof(Index));
        }
    }
}
