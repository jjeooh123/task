using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using ProjectManager.DataAccess;
using ProjectManager.DataAccess.Repositories;
using ProjectManager.ProjectManager.Application.Core.Models;

namespace ProjectManager.Tests
{
    public class EmployeesRepositoryTests : IDisposable
    {
        private readonly SqliteConnection _connection;
        private readonly ProjectManagerDbContext _context;
        private readonly EmployeesRepository _repo;

        public EmployeesRepositoryTests()
        {
            _connection = new SqliteConnection("Filename=:memory:");
            _connection.Open();

            var options = new DbContextOptionsBuilder<ProjectManagerDbContext>()
                .UseSqlite(_connection)
                .Options;

            _context = new ProjectManagerDbContext(options);

            _context.Database.EnsureCreated();

            _repo = new EmployeesRepository(_context);
        }

        public void Dispose()
        {
            _context.Dispose();
            _connection.Close();
        }

        [Fact]
        public async Task CreateAsync_ShouldCreateEmployee()
        {
            var employee = new Employee
            {
                FirstName = "John",
                LastName = "Doe",
                Email = "john@test.com"
            };

            var id = await _repo.CreateAsync(employee);

            Assert.True(id > 0);
        }

        [Fact]
        public async Task GetByIdAsync_ShouldReturnEmployee()
        {
            var id = await _repo.CreateAsync(new Employee
            {
                FirstName = "John",
                LastName = "Doe",
                Email = "john@test.com"
            });

            var result = await _repo.GetByIdAsync(id);

            Assert.Equal(id, result.Id);
            Assert.Equal("John", result.FirstName);
        }

        [Fact]
        public async Task GetAsync_ShouldReturnEmptyList_WhenNoEmployees()
        {
            var result = await _repo.GetAsync();

            Assert.Empty(result);
        }

        [Fact]
        public async Task GetAsync_ShouldReturnAllEmployees()
        {
            await _repo.CreateAsync(new Employee { FirstName = "A", LastName = "A", Email = "a@test.com" });
            await _repo.CreateAsync(new Employee { FirstName = "B", LastName = "B", Email = "b@test.com" });

            var result = await _repo.GetAsync();

            Assert.Equal(2, result.Count);
        }

        [Fact]
        public async Task UpdateAsync_ShouldNotAffectOtherEmployees()
        {
            var id1 = await _repo.CreateAsync(new Employee { FirstName = "A", LastName = "A", Email = "a@test.com" });
            var id2 = await _repo.CreateAsync(new Employee { FirstName = "B", LastName = "B", Email = "b@test.com" });

            await _repo.UpdateAsync(new Employee
            {
                Id = id1,
                FirstName = "Updated",
                LastName = "A",
                Email = "updated@test.com"
            });

            var e1 = await _repo.GetByIdAsync(id1);
            var e2 = await _repo.GetByIdAsync(id2);

            Assert.Equal("Updated", e1.FirstName);
            Assert.Equal("B", e2.FirstName);
        }

        [Fact]
        public async Task GetByIdAsync_ShouldThrow_WhenNotFound()
        {
            await Assert.ThrowsAsync<KeyNotFoundException>(
                () => _repo.GetByIdAsync(999));
        }

        [Fact]
        public async Task DeleteAsync_ShouldDeleteEmployee()
        {
            var id = await _repo.CreateAsync(new Employee
            {
                FirstName = "John",
                LastName = "Doe",
                Email = "john@test.com"
            });

            await _repo.DeleteAsync(id);

            await Assert.ThrowsAsync<KeyNotFoundException>(
                () => _repo.GetByIdAsync(id));
        }

        [Fact]
        public async Task DeleteAsync_ShouldThrow_WhenNotFound()
        {
            await Assert.ThrowsAsync<KeyNotFoundException>(
                () => _repo.DeleteAsync(123));
        }

        [Fact]
        public async Task UpdateAsync_ShouldUpdateEmployee()
        {
            var id = await _repo.CreateAsync(new Employee
            {
                FirstName = "John",
                LastName = "Doe",
                Email = "john@test.com"
            });

            await _repo.UpdateAsync(new Employee
            {
                Id = id,
                FirstName = "Jane",
                LastName = "Doe",
                Email = "jane@test.com"
            });

            var result = await _repo.GetByIdAsync(id);

            Assert.Equal("Jane", result.FirstName);
            Assert.Equal("jane@test.com", result.Email);
        }

        [Fact]
        public async Task UpdateAsync_ShouldThrow_WhenNotFound()
        {
            await Assert.ThrowsAsync<KeyNotFoundException>(
                () => _repo.UpdateAsync(new Employee
                {
                    Id = 999,
                    FirstName = "Ghost",
                    LastName = "User",
                    Email = "ghost@test.com"
                }));
        }

        [Fact]
        public async Task CreateAsync_ShouldThrow_WhenEmailDuplicate()
        {
            await _repo.CreateAsync(new Employee
            {
                FirstName = "John",
                LastName = "Doe",
                Email = "dup@test.com"
            });

            await Assert.ThrowsAsync<InvalidOperationException>(
                () => _repo.CreateAsync(new Employee
                {
                    FirstName = "Jane",
                    LastName = "Doe",
                    Email = "dup@test.com"
                }));
        }

        [Fact]
        public async Task UpdateAsync_ShouldThrow_WhenDuplicateEmail()
        {
            var id1 = await _repo.CreateAsync(new Employee { FirstName = "A", LastName = "A", Email = "a@test.com" });
            var id2 = await _repo.CreateAsync(new Employee { FirstName = "B", LastName = "B", Email = "b@test.com" });

            await Assert.ThrowsAsync<InvalidOperationException>(() =>
                _repo.UpdateAsync(new Employee
                {
                    Id = id2,
                    FirstName = "B",
                    LastName = "B",
                    Email = "a@test.com"
                }));
        }
    }
}