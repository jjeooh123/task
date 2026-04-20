using Microsoft.EntityFrameworkCore;
using ProjectManager.DataAccess.Entities;
using ProjectManager.ProjectManager.Application.Core.Models;
using ProjectManager.ProjectManager.DataAccess.Mappers;
using ProjectManager.ProjectManager.DataAccess.Repositories.Interfaces;

namespace ProjectManager.DataAccess.Repositories
{

    public class EmployeesRepository : IEmployeesRepository
    {
        private ProjectManagerDbContext _context;

        public EmployeesRepository(ProjectManagerDbContext context)
        {
            _context = context;
        }

        public async Task<List<Employee>> GetAsync()
        {
            var EmployeeEntities = await _context.Employees
                .AsNoTracking()
                .ToListAsync();

            return EmployeeEntities.Select(x => EmployeeMapper.ToDomain(x)).ToList();
        }

        public async Task<Employee> GetByIdAsync(int id)
        {
            var EmployeeEntities = await _context.Employees
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id == id);

            if (EmployeeEntities == null)
                throw new KeyNotFoundException($"Employee {id} not found");

            return EmployeeMapper.ToDomain(EmployeeEntities);
        }

        public async Task<int> CreateAsync(Employee employee)
        {
            var EmployeeEntity = EmployeeMapper.ToEntity(employee);

            try
            {
                await _context.AddAsync(EmployeeEntity);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException ex)
            {
                throw new InvalidOperationException($"Employee with email {employee.Email} already exists", ex);
            }
            return EmployeeEntity.Id;
        }

        public async Task DeleteAsync(int id)
        {
            try
            {
                var affected = await _context.Employees
                    .Where(x => x.Id == id)
                    .ExecuteDeleteAsync();

                if (affected == 0)
                    throw new KeyNotFoundException($"Employee {id} not found");
            }
            catch (Microsoft.Data.Sqlite.SqliteException ex)
            {
                throw new InvalidOperationException($"cannot delete employee {id} - integrity constraint ", ex);
            }
        }

        public async Task UpdateAsync(Employee employee)
        {
            int affected = 0;
            try
            {
                affected = await _context.Employees
                    .Where(x => x.Id == employee.Id)
                    .ExecuteUpdateAsync(x => x
                        .SetProperty(p => p.FirstName, p => employee.FirstName)
                        .SetProperty(p => p.LastName, p => employee.LastName)
                        .SetProperty(p => p.MiddleName, p => employee.MiddleName)
                        .SetProperty(p => p.Email, p => employee.Email));
            }
            catch (DbUpdateException ex)
            {
                throw new InvalidOperationException($"Employee with email {employee.Email} already exists", ex);
            }
            catch (Microsoft.Data.Sqlite.SqliteException ex)
            {
                throw new InvalidOperationException($"Employee with email {employee.Email} already exists", ex);
            }
            if (affected == 0)
                throw new KeyNotFoundException($"Employee {employee.Id} not found");
        }

        public async Task<List<Employee>> FindByNameAsync(string name)
        {
            var EmployeeEntitys = await _context.Employees
                .AsNoTracking()
                .Where(x => x.FirstName.Contains(name))
                .OrderBy(x => x.FirstName)
                .Take(10)
                .ToListAsync();

            return EmployeeEntitys.Select(x => EmployeeMapper.ToDomain(x)).ToList();
        }
    }
}
