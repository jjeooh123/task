using ProjectManager.ProjectManager.Application.Core.Models;

namespace ProjectManager.ProjectManager.DataAccess.Repositories.Interfaces
{
    public interface IEmployeesRepository
    {
        Task<int> CreateAsync(Employee employee);
        Task DeleteAsync(int id);
        Task<List<Employee>> GetAsync();
        Task<Employee> GetByIdAsync(int id);
        Task UpdateAsync(Employee employee);

        Task<List<Employee>> FindByNameAsync(string name);
    }
}
