using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Smart_HR__Human_Resource_System__.Services;
using Smart_HR__Human_Resource_System__.ViewModels;

namespace Smart_HR__Human_Resource_System__.Controllers
{
    [Authorize]
    public class EmployeesController : Controller
    {
        private readonly IEmployeeService _service;

        public EmployeesController(IEmployeeService service) => _service = service;

        public async Task<IActionResult> Index(string? search, int? departmentId)
        {
            ViewBag.Search = search;
            ViewBag.Departments = await DepartmentListAsync();
            ViewBag.DepartmentId = departmentId;
            return View(await _service.GetAllAsync(search, departmentId));
        }

        public async Task<IActionResult> Details(int id)
        {
            var employee = await _service.GetByIdAsync(id);
            return employee == null ? NotFound() : View(employee);
        }

        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create() =>
            View(new EmployeeFormViewModel { Departments = await DepartmentListAsync() });

        [Authorize(Roles = "Admin")]
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(EmployeeFormViewModel model)
        {
            if (!ModelState.IsValid)
            {
                model.Departments = await DepartmentListAsync();
                return View(model);
            }

            await _service.CreateAsync(model);
            return RedirectToAction(nameof(Index));
        }

        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(int id)
        {
            var e = await _service.GetByIdAsync(id);
            if (e == null) return NotFound();

            return View(new EmployeeFormViewModel
            {
                Id = e.Id,
                Name = e.Name,
                Email = e.Email,
                Phone = e.Phone,
                JoiningDate = e.JoiningDate,
                DepartmentId = e.DepartmentId,
                Departments = await DepartmentListAsync()
            });
        }

        [Authorize(Roles = "Admin")]
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(EmployeeFormViewModel model)
        {
            if (!ModelState.IsValid)
            {
                model.Departments = await DepartmentListAsync();
                return View(model);
            }

            var updated = await _service.UpdateAsync(model);
            return updated ? RedirectToAction(nameof(Index)) : NotFound();
        }

        [Authorize(Roles = "Admin")]
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            await _service.DeleteAsync(id);
            return RedirectToAction(nameof(Index));
        }

        private async Task<List<SelectListItem>> DepartmentListAsync() =>
            (await _service.GetDepartmentsAsync())
                .Select(d => new SelectListItem(d.Name, d.Id.ToString()))
                .ToList();
    }
} 