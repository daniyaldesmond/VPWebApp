using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using EmployeeManagement.Models;
using EmployeeManagement.Repositories;

namespace EmployeeManagement.Controllers
{
    [Authorize(Roles = "Admin")]
    public class DepartmentController : Controller
    {
        private readonly IDepartmentRepository _departmentRepo;
        private readonly IEmployeeRepository _employeeRepo;

        public DepartmentController(IDepartmentRepository departmentRepo, IEmployeeRepository employeeRepo)
        {
            _departmentRepo = departmentRepo;
            _employeeRepo = employeeRepo;
        }

        public async Task<IActionResult> Index()
        {
            var depts = await _departmentRepo.GetAllAsync();
            return View(depts);
        }

        public async Task<IActionResult> Details(int id)
        {
            var dept = await _departmentRepo.GetByIdAsync(id);
            if (dept == null) return NotFound();
            return View(dept);
        }

        [HttpGet]
        public async Task<IActionResult> GetCreateOrEditModal(int? id)
        {
            Department dept = new Department();
            if (id.HasValue && id.Value > 0)
            {
                var existing = await _departmentRepo.GetByIdAsync(id.Value);
                if (existing != null) dept = existing;
            }

            ViewBag.Employees = await _employeeRepo.GetAllActiveAsync();
            return PartialView("_CreateEditModal", dept);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Save(Department model)
        {
            if (ModelState.IsValid)
            {
                if (model.Id == 0)
                {
                    await _departmentRepo.AddAsync(model);
                }
                else
                {
                    await _departmentRepo.UpdateAsync(model);
                }
                return Json(new { success = true, message = "Department saved successfully!" });
            }

            var errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage);
            return Json(new { success = false, message = string.Join(" ", errors) });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var dept = await _departmentRepo.GetByIdAsync(id);
                if (dept == null) return Json(new { success = false, message = "Department not found." });

                if (dept.Employees.Any(e => e.IsActive))
                {
                    return Json(new { success = false, message = "Cannot delete department that contains active employees. Please reassign them first." });
                }

                await _departmentRepo.DeleteAsync(id);
                return Json(new { success = true, message = "Department deleted successfully!" });
            }
            catch (Exception)
            {
                return Json(new { success = false, message = "An error occurred while deleting the department. It may have active dependencies." });
            }
        }
    }
}
