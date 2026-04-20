using ProjectManager.ProjectManager.Application.Core.Models;

namespace ProjectManager.ProjectManager.Application.Services.Interfaces
{
    public interface IEmployeeService
    {
        Task<int> CreateEmployeeAsync(Employee employee);
        Task DeleteEmployeeAsync(int id);
        Task<List<Employee>> GetAllEmployeesAsync();
        Task<Employee> GetEmployeeAsync(int id);
        Task UpdateEmployeeAsync(Employee employee);
        Task<List<Employee>> SearchEmployeeByNameAsync(string name);
    }
}
