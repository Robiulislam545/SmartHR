using Microsoft.EntityFrameworkCore;
using Smart_HR__Human_Resource_System__.Data;
using Smart_HR__Human_Resource_System__.Models;
using Smart_HR__Human_Resource_System__.ViewModels;

namespace Smart_HR__Human_Resource_System__.Services
{
    public class EmployeeService : IEmployeeService
    {
        private readonly ApplicationDbContext _db;

        public EmployeeService(ApplicationDbContext db) => _db = db;

        public async Task<List<Employee>> GetAllAsync(string? search, int? departmentId)
        {
            var query = _db.Employees.Include(e => e.Department).AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
                query = query.Where(e => e.Name.Contains(search) || e.Email.Contains(search));

            if (departmentId != null)
                query = query.Where(e => e.DepartmentId == departmentId);

            return await query.OrderBy(e => e.Name).ToListAsync();
        }

        public Task<Employee?> GetByIdAsync(int id) =>
            _db.Employees.Include(e => e.Department).FirstOrDefaultAsync(e => e.Id == id);

        public Task<List<Department>> GetDepartmentsAsync() =>
            _db.Departments.OrderBy(d => d.Name).ToListAsync();

        public async Task CreateAsync(EmployeeFormViewModel model)
        {
            var employee = new Employee();
            Copy(model, employee);
            _db.Employees.Add(employee);
            await _db.SaveChangesAsync();
        }

        public async Task<bool> UpdateAsync(EmployeeFormViewModel model)
        {
            var employee = await _db.Employees.FindAsync(model.Id);
            if (employee == null) return false;

            Copy(model, employee);
            await _db.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var employee = await _db.Employees.FindAsync(id);
            if (employee == null) return false;

            _db.Employees.Remove(employee);
            await _db.SaveChangesAsync();
            return true;
        }

        private static void Copy(EmployeeFormViewModel from, Employee to)
        {
            to.Name = from.Name;
            to.Email = from.Email;
            to.Phone = from.Phone;
            to.JoiningDate = from.JoiningDate;
            to.DepartmentId = from.DepartmentId;
        }
    }
}