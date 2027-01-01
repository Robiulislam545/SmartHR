using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Smart_HR__Human_Resource_System__.Data;
using Smart_HR__Human_Resource_System__.Models;

namespace Smart_HR__Human_Resource_System__.Controllers
{
    [Authorize]
    public class DepartmentsController : Controller
    {
        private readonly ApplicationDbContext _db;

        public DepartmentsController(ApplicationDbContext db) => _db = db;

        public async Task<IActionResult> Index() =>
            View(await _db.Departments.ToListAsync());

        [Authorize(Roles = "Admin")]
        public IActionResult Create() => View();

        [Authorize(Roles = "Admin")]
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Name")] Department department)
        {
            if (!ModelState.IsValid) return View(department);

            _db.Departments.Add(department);
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(int id)
        {
            var department = await _db.Departments.FindAsync(id);
            return department == null ? NotFound() : View(department);
        }

        [Authorize(Roles = "Admin")]
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit([Bind("Id,Name")] Department department)
        {
            if (!ModelState.IsValid) return View(department);

            _db.Departments.Update(department);
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        [Authorize(Roles = "Admin")]
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var department = await _db.Departments.FindAsync(id);
            if (department == null) return NotFound();

            if (await _db.Employees.AnyAsync(e => e.DepartmentId == id))
            {
                TempData["Error"] = "এই Department-এ Employee আছে, তাই delete করা যাবে না।";
            }
            else
            {
                _db.Departments.Remove(department);
                await _db.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }
    }
} 