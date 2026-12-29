using Smart_HR__Human_Resource_System__.Models;
using Smart_HR__Human_Resource_System__.ViewModels;

namespace Smart_HR__Human_Resource_System__.Services
{
    public interface IEmployeeService
    {
        Task<List<Employee>> GetAllAsync(string? search, int? departmentId);
        Task<Employee?> GetByIdAsync(int id);
        Task<List<Department>> GetDepartmentsAsync();
        Task CreateAsync(EmployeeFormViewModel model);
        Task<bool> UpdateAsync(EmployeeFormViewModel model);
        Task<bool> DeleteAsync(int id);
 















   }
}
