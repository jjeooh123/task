using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using ProjectManager.DataAccess;
using ProjectManager.DataAccess.Repositories;
using ProjectManager.ProjectManager.Application.Core.Models;
namespace ProjectManager.Tests
{
    public class ProjectsRepositoryTests : IDisposable
    {
        private readonly SqliteConnection _connection;
        private readonly ProjectManagerDbContext _context;
        private readonly ProjectsRepository _repo;
        private readonly EmployeesRepository _employeesRepo;

        public ProjectsRepositoryTests()
        {
            _connection = new SqliteConnection("Filename=:memory:");
            _connection.Open();

            var options = new DbContextOptionsBuilder<ProjectManagerDbContext>()
                .UseSqlite(_connection)
                .Options;

            _context = new ProjectManagerDbContext(options);
            _context.Database.EnsureCreated();

            _repo = new ProjectsRepository(_context);
            _employeesRepo = new EmployeesRepository(_context);
        }

        public void Dispose()
        {
            _context.Dispose();
            _connection.Close();
        }

        [Fact]
        public async Task CreateAsync_ShouldCreateProject()
        {
            var employeeId = await _employeesRepo.CreateAsync(new Employee
            {
                FirstName = "John",
                LastName = "Doe",
                Email = "john@test.com"
            });

            var project = new Project
            {
                Name = "Test",
                CustomerCompany = "CustomerCompany",
                ContractorCompany = "ContractorCompany",
                Priority = 10,
                StartDate = DateTime.Now,
                EndDate = DateTime.Now.AddDays(30),
                ManagerId = 1
            };

            var id = await _repo.CreateAsync(project);

            Assert.True(id > 0);
        }

        [Fact]
        public async Task GetByIdAsync_ShouldThrow_WhenNotFound()
        {
            await Assert.ThrowsAsync<KeyNotFoundException>(
                () => _repo.GetByIdAsync(999));
        }

        [Fact]
        public async Task DeleteAsync_ShouldThrow_WhenNotFound()
        {
            await Assert.ThrowsAsync<KeyNotFoundException>(
                () => _repo.DeleteAsync(999));
        }

        [Fact]
        public async Task UpdateAsync_ShouldThrow_WhenNotFound()
        {
            await Assert.ThrowsAsync<KeyNotFoundException>(() =>
                _repo.UpdateAsync(new Project
                {
                    Id = 999,
                    Name = "Ghost"
                }));
        }

        [Fact]
        public async Task AddEmployeeAsync_ShouldAssignEmployee()
        {
            var employeeId = await _employeesRepo.CreateAsync(new Employee
            {
                FirstName = "John",
                LastName = "Doe",
                Email = "john@test.com"
            });

            var projectId = await _repo.CreateAsync(new Project
            {
                Name = "Test",
                CustomerCompany = "CustomerCompany",
                ContractorCompany = "ContractorCompany",
                Priority = 10,
                StartDate = DateTime.Now,
                EndDate = DateTime.Now.AddDays(30),
                ManagerId = employeeId
            });

            await _repo.AddEmployeeAsync(employeeId, projectId);

            var project = await _repo.GetByIdAsync(projectId);

            Assert.Contains(project.EmployeeIds, id => id == employeeId);
        }

        [Fact]
        public async Task AddEmployeeAsync_ShouldThrow_WhenDuplicate()
        {
            var employeeId = await _employeesRepo.CreateAsync(new Employee
            {
                FirstName = "John",
                LastName = "Doe",
                Email = "john@test.com"
            });

            var projectId = await _repo.CreateAsync(new Project
            {
                Name = "Test",
                CustomerCompany = "CustomerCompany",
                ContractorCompany = "ContractorCompany",
                Priority = 10,
                StartDate = DateTime.Now,
                EndDate = DateTime.Now.AddDays(30),
                ManagerId = employeeId
            });

            await _repo.AddEmployeeAsync(employeeId, projectId);

            await Assert.ThrowsAsync<InvalidOperationException>(
                () => _repo.AddEmployeeAsync(employeeId, projectId));
        }

        [Fact]
        public async Task RemoveEmployeeAsync_ShouldRemoveEmployee()
        {
            var employeeId = await _employeesRepo.CreateAsync(new Employee
            {
                FirstName = "John",
                LastName = "Doe",
                Email = "john@test.com"
            });

            var projectId = await _repo.CreateAsync(new Project
            {
                Name = "Test",
                CustomerCompany = "CustomerCompany",
                ContractorCompany = "ContractorCompany",
                Priority = 10,
                StartDate = DateTime.Now,
                EndDate = DateTime.Now.AddDays(30),
                ManagerId = employeeId
            });

            await _repo.AddEmployeeAsync(employeeId, projectId);
            await _repo.RemoveEmployeeAsync(employeeId, projectId);

            var project = await _repo.GetByIdAsync(projectId);

            Assert.DoesNotContain(project.EmployeeIds, id => id == employeeId);
        }

        [Fact]
        public async Task RemoveEmployeeAsync_ShouldThrow_WhenNotAssigned()
        {
            var employeeId = await _employeesRepo.CreateAsync(new Employee
            {
                FirstName = "John",
                LastName = "Doe",
                Email = "john@test.com"
            });

            var projectId = await _repo.CreateAsync(new Project
            {
                Name = "Test",
                CustomerCompany = "CustomerCompany",
                ContractorCompany = "ContractorCompany",
                Priority = 10,
                StartDate = DateTime.Now,
                EndDate = DateTime.Now.AddDays(30),
                ManagerId = employeeId
            });

            await Assert.ThrowsAsync<InvalidOperationException>(
                () => _repo.RemoveEmployeeAsync(employeeId, projectId));
        }
    }
}