using ProjectManager.ProjectManager.Application.Core.Models;
using ProjectManager.ProjectManager.Application.Services.Interfaces;
using ProjectManager.ProjectManager.DataAccess.Repositories.Interfaces;

namespace ProjectManager.ProjectManager.Application.Services
{
    public class EmployeeService : IEmployeeService
    {
        private IEmployeesRepository _employeesRepository;

        public EmployeeService(IEmployeesRepository employeesRepository)
        {
            _employeesRepository = employeesRepository;
        }

        public async Task<List<Employee>> GetAllEmployeesAsync()
        {
            return await _employeesRepository.GetAsync();
        }

        public async Task<Employee> GetEmployeeAsync(int id)
        {
            return await _employeesRepository.GetByIdAsync(id);
        }

        public async Task<int> CreateEmployeeAsync(Employee employee)
        {
            return await _employeesRepository.CreateAsync(employee);
        }

        public async Task UpdateEmployeeAsync(Employee employee)
        {
            await _employeesRepository.UpdateAsync(employee);
        }

        public async Task DeleteEmployeeAsync(int id)
        {
            await _employeesRepository.DeleteAsync(id);
        }

        public async Task<List<Employee>> SearchEmployeeByNameAsync(string name)
        {
            return await _employeesRepository.FindByNameAsync(name);
        }
    }
}
