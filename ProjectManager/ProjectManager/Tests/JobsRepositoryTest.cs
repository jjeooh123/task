using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using ProjectManager.DataAccess;
using ProjectManager.DataAccess.Repositories;
using ProjectManager.ProjectManager.Application.Core.Models;
using ProjectManager.ProjectManager.DataAccess.Repositories;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectManager.Tests
{
    public class JobRepositoryTests : IDisposable
    {
        private readonly SqliteConnection _connection;
        private readonly ProjectManagerDbContext _context;
        private readonly JobsRepository _repo;
        private readonly EmployeesRepository _employeesRepo;

        public JobRepositoryTests() 
        {
            _connection = new SqliteConnection("Filename=:memory:");
            _connection.Open();

            var options = new DbContextOptionsBuilder<ProjectManagerDbContext>()
                .UseSqlite(_connection)
                .Options;

            _context = new ProjectManagerDbContext(options);

            _context.Database.EnsureCreated();

            _repo = new JobsRepository(_context);
            _employeesRepo = new EmployeesRepository(_context);
        }

        public void Dispose()
        {
            _context.Dispose();
            _connection.Close();
        }

        [Fact]
        public async Task CreateAsync_ShouldCreateJob()
        {
            var Aemployee = new Employee { FirstName = "1A", LastName = "1B", Email = "1e@m.com" };
            var Bemployee = new Employee { FirstName = "2A", LastName = "2B", Email = "2e@m.com" };
            var AemployeeId = await _employeesRepo.CreateAsync(Aemployee);
            var BemployeeId = await _employeesRepo.CreateAsync(Bemployee);
            var job = new Job { Name = "Test", AuthorId = AemployeeId, AssigneeId = BemployeeId, Status = JobStatus.Done, Commentary = "c", Priority = 10 };

            var id = await _repo.CreateAsync(job);

            Assert.True(id > 0);
        }

        [Fact]
        public async Task CreateAsync_ShouldCreateMultipleJobsWithSameAuthor()
        {
            var author = new Employee { FirstName = "Test", LastName = "Author", Email = "author@test.com" };
            var Assignee = new Employee { FirstName = "2A", LastName = "Assignee", Email = "2e@m.com" };
            var authorId = await _employeesRepo.CreateAsync(author);
            var AssigneeId = await _employeesRepo.CreateAsync(Assignee);
            var job1 = new Job { Name = "Task 1", AuthorId = authorId, AssigneeId = AssigneeId, Status = JobStatus.InProgress, Commentary = "First task", Priority = 1 };
            var job2 = new Job { Name = "Task 2", AuthorId = authorId, AssigneeId = AssigneeId, Status = JobStatus.InProgress, Commentary = "Second task", Priority = 2 };

            var id1 = await _repo.CreateAsync(job1);
            var id2 = await _repo.CreateAsync(job2);

            Assert.True(id1 > 0);
            Assert.True(id2 > 0);
        }

        [Fact]
        public async Task CreateAsync_ShouldCreateJobsWithDifferentAuthors()
        {
            var author1 = new Employee { FirstName = "Author1", LastName = "Last", Email = "a1@test.com" };
            var author2 = new Employee { FirstName = "Author2", LastName = "Last", Email = "a2@test.com" };
            var author1Id = await _employeesRepo.CreateAsync(author1);
            var author2Id = await _employeesRepo.CreateAsync(author2);
            var job1 = new Job { Name = "Task 1", AuthorId = author1Id, AssigneeId = author2Id, Status = JobStatus.Done, Commentary = "Task by author1", Priority = 1 };
            var job2 = new Job { Name = "Task 2", AuthorId = author2Id, AssigneeId = author1Id, Status = JobStatus.Done, Commentary = "Task by author2", Priority = 2 };

            var id1 = await _repo.CreateAsync(job1);
            var id2 = await _repo.CreateAsync(job2);

            Assert.True(id1 > 0);
            Assert.True(id2 > 0);
        }

        [Fact]
        public async Task CreateAsync_ShouldCreateJobWithSameAuthorAndAssignee()
        {
            var samePerson = new Employee { FirstName = "Same", LastName = "Person", Email = "same@test.com" };
            var samePersonId = await _employeesRepo.CreateAsync(samePerson);
            var job = new Job { Name = "Self-Assigned Task", AuthorId = samePersonId, AssigneeId = samePersonId, Status = JobStatus.InProgress, Commentary = "I am doing this myself", Priority = 5 };

            var id = await _repo.CreateAsync(job);

            Assert.True(id > 0);
        }

        public async Task CreateAsync_ShouldCreateJobWithNullAssignee()
        {
            var author = new Employee { FirstName = "Author", LastName = "Last", Email = "author@test.com" };
            var authorId = await _employeesRepo.CreateAsync(author);
            var job = new Job { Name = "Unassigned Task", AuthorId = authorId, AssigneeId = null, Status = JobStatus.InProgress, Commentary = "No assignee yet", Priority = 3 };

            var id = await _repo.CreateAsync(job);

            Assert.True(id > 0);
        }

        public async Task CreateAsync_ShouldCreateJobWithNullAssignee1()
        {
            var author = new Employee { FirstName = "Author", LastName = "Last", Email = "author@test.com" };
            var authorId = await _employeesRepo.CreateAsync(author);
            var job = new Job { Name = "Unassigned Task", AuthorId = authorId, AssigneeId = 999, Status = JobStatus.InProgress, Commentary = "No assignee yet", Priority = 3 };

            var id = await _repo.CreateAsync(job);

            Assert.True(id > 0);
        }

        [Fact]
        public async Task GetById_ShouldReturnSingleJob()
        {
            var author = new Employee { FirstName = "Test", LastName = "Author", Email = "test@test.com" };
            var authorId = await _employeesRepo.CreateAsync(author);
            var job = new Job { Name = "Single Task", AuthorId = authorId, AssigneeId = authorId, Status = JobStatus.Done, Commentary = "Test", Priority = 1 };
            var jobId = await _repo.CreateAsync(job);

            var retrievedJob = await _repo.GetAsync();
            var retjob = retrievedJob.First();

            Assert.NotNull(retrievedJob);
            Assert.Equal(job.Name, retjob.Name);
            Assert.Equal(job.Status, retjob.Status);
            Assert.Equal(job.Priority, retjob.Priority);
        }

        [Fact]
        public async Task GetAllAsync_ShouldReturnMultipleJobs()
        {
            var author = new Employee { FirstName = "Test", LastName = "Author", Email = "test@test.com" };
            var authorId = await _employeesRepo.CreateAsync(author);
            var job1 = new Job { Name = "Task 1", AuthorId = authorId, AssigneeId = authorId, Status = JobStatus.Done, Commentary = "Test", Priority = 1 };
            var job2 = new Job { Name = "Task 2", AuthorId = authorId, AssigneeId = authorId, Status = JobStatus.InProgress, Commentary = "Test", Priority = 2 };
            var job3 = new Job { Name = "Task 3", AuthorId = authorId, AssigneeId = authorId, Status = JobStatus.ToDo, Commentary = "Test", Priority = 3 };
            await _repo.CreateAsync(job1);
            await _repo.CreateAsync(job2);
            await _repo.CreateAsync(job3);

            var jobs = await _repo.GetAsync();

            Assert.NotNull(jobs);
            Assert.Equal(3, jobs.Count);
        }

        [Fact]
        public async Task GetAllAsync_ShouldReturnEmptyListWhenNoJobs()
        {
            var jobs = await _repo.GetAsync();

            Assert.NotNull(jobs);
            Assert.Empty(jobs);
        }

        [Fact]
        public async Task GetByIdAsync_ShouldReturnJobById()
        {
            var author = new Employee { FirstName = "Test", LastName = "Author", Email = "test@test.com" };
            var authorId = await _employeesRepo.CreateAsync(author);
            var job = new Job { Name = "Test Job", AuthorId = authorId, AssigneeId = authorId, Status = JobStatus.Done, Commentary = "Test", Priority = 1 };
            var jobId = await _repo.CreateAsync(job);

            var retrievedJob = await _repo.GetByIdAsync(jobId);

            Assert.NotNull(retrievedJob);
            Assert.Equal(job.Name, retrievedJob.Name);
            Assert.Equal(job.Status, retrievedJob.Status);
        }

        [Fact]
        public async Task GetByIdAsync_ShouldReturnSpecificJobFromMultiple()
        {
            var author = new Employee { FirstName = "Test", LastName = "Author", Email = "test@test.com" };
            var authorId = await _employeesRepo.CreateAsync(author);
            var job1 = new Job { Name = "Task 1", AuthorId = authorId, AssigneeId = authorId, Status = JobStatus.Done, Commentary = "Test", Priority = 1 };
            var job2 = new Job { Name = "Task 2", AuthorId = authorId, AssigneeId = authorId, Status = JobStatus.InProgress, Commentary = "Test", Priority = 2 };
            var job3 = new Job { Name = "Task 3", AuthorId = authorId, AssigneeId = authorId, Status = JobStatus.ToDo, Commentary = "Test", Priority = 3 };
            var id1 = await _repo.CreateAsync(job1);
            var id2 = await _repo.CreateAsync(job2);
            var id3 = await _repo.CreateAsync(job3);

            var job1Retrieved = await _repo.GetByIdAsync(id1);
            var job2Retrieved = await _repo.GetByIdAsync(id2);
            var job3Retrieved = await _repo.GetByIdAsync(id3);

            Assert.NotNull(job1Retrieved);
            Assert.NotNull(job2Retrieved);
            Assert.NotNull(job3Retrieved);
            Assert.Equal("Task 1", job1Retrieved.Name);
            Assert.Equal("Task 2", job2Retrieved.Name);
            Assert.Equal("Task 3", job3Retrieved.Name);
        }

        [Fact]
        public async Task UpdateAsync_ShouldUpdateJob()
        {
            var author = new Employee { FirstName = "Test", LastName = "Author", Email = "test@test.com" };
            var authorId = await _employeesRepo.CreateAsync(author);
            var job = new Job { Name = "Original Task", AuthorId = authorId, AssigneeId = authorId, Status = JobStatus.Done, Commentary = "Original", Priority = 1 };
            job.Id = await _repo.CreateAsync(job);
            job.Status = JobStatus.InProgress;
            job.Commentary = "Updated";
            job.Priority = 5;

            await _repo.UpdateAsync(job);
            var updatedJob = await _repo.GetByIdAsync(job.Id);

            Assert.NotNull(updatedJob);
            Assert.Equal("Updated", updatedJob.Commentary);
            Assert.Equal(5, updatedJob.Priority);
            Assert.Equal(JobStatus.InProgress, updatedJob.Status);
        }

        [Fact]
        public async Task UpdateAsync_ShouldUpdateAuthorWithoutBreakingJob()
        {
            var author = new Employee { FirstName = "OldAuthor", LastName = "Last", Email = "old@test.com" };
            author.Id = await _employeesRepo.CreateAsync(author);
            var assigneeId = await _employeesRepo.CreateAsync(new Employee { FirstName = "Assignee", LastName = "Last", Email = "assignee@test.com" });
            var job = new Job { Name = "Test Task", AuthorId = author.Id, AssigneeId = assigneeId, Status = JobStatus.Done, Commentary = "Test", Priority = 1 };
            var jobId = await _repo.CreateAsync(job);
            author.FirstName = "NewAuthor";

            _employeesRepo.UpdateAsync(author);
            var updatedJob = await _repo.GetByIdAsync(jobId);
            var updatedAuthor = await _employeesRepo.GetByIdAsync(updatedJob.AuthorId);

            Assert.NotNull(updatedJob);
            Assert.Equal(updatedAuthor.FirstName, author.FirstName);
            Assert.Equal(updatedAuthor.MiddleName, author.MiddleName);
            Assert.Equal(updatedAuthor.LastName, author.LastName);
            Assert.Equal(updatedAuthor.Email, author.Email);
            Assert.Equal(updatedJob.Name, job.Name);
            Assert.Equal(updatedJob.AuthorId, author.Id);
            Assert.Equal(updatedJob.AssigneeId, assigneeId);
        }

        [Fact]
        public async Task UpdateEmployeeAsync_ShouldNotBreakAssignedJobs()
        {
            var author = new Employee { FirstName = "Author", LastName = "Last", Email = "author@test.com" };
            var authorId = await _employeesRepo.CreateAsync(author);
            var assignee = new Employee { FirstName = "OldAssignee", LastName = "Last", Email = "oldassignee@test.com" };
            var assigneeId = await _employeesRepo.CreateAsync(assignee);
            var job = new Job { Name = "Test Task", AuthorId = authorId, AssigneeId = assigneeId, Status = JobStatus.Done, Commentary = "Test", Priority = 1 };
            var jobId = await _repo.CreateAsync(job);
            var updatedAssignee = new Employee { Id = assigneeId, FirstName = "NewAssignee", LastName = "Last", Email = "newassignee@test.com" };

            _employeesRepo.UpdateAsync(updatedAssignee);

            var jobAfterUpdate = await _repo.GetByIdAsync(jobId);
            Assert.NotNull(jobAfterUpdate);
            Assert.Equal(assigneeId, jobAfterUpdate.AssigneeId);
        }

        [Fact]
        public async Task DeleteAsync_ShouldDeleteSingleJob()
        {
            var author = new Employee { FirstName = "Test", LastName = "Author", Email = "test@test.com" };
            var authorId = await _employeesRepo.CreateAsync(author);
            var job = new Job { Name = "Single Task", AuthorId = authorId, AssigneeId = authorId, Status = JobStatus.Done, Commentary = "Test", Priority = 1 };
            var jobId = await _repo.CreateAsync(job);

            await _repo.DeleteAsync(jobId);

            Assert.Empty(await _repo.GetAsync());
        }

        [Fact]
        public async Task DeleteAsync_ShouldDeleteOneFromMultipleJobs()
        {
            var author = new Employee { FirstName = "Test", LastName = "Author", Email = "test@test.com" };
            var authorId = await _employeesRepo.CreateAsync(author);
            var job1 = new Job { Name = "Task 1", AuthorId = authorId, AssigneeId = authorId, Status = JobStatus.Done, Commentary = "Test", Priority = 1 };
            var job2 = new Job { Name = "Task 2", AuthorId = authorId, AssigneeId = authorId, Status = JobStatus.InProgress, Commentary = "Test", Priority = 2 };
            var job3 = new Job { Name = "Task 3", AuthorId = authorId, AssigneeId = authorId, Status = JobStatus.ToDo, Commentary = "Test", Priority = 3 };
            var id1 = await _repo.CreateAsync(job1);
            var id2 = await _repo.CreateAsync(job2);
            var id3 = await _repo.CreateAsync(job3);

            await _repo.DeleteAsync(id2);

            var allJobs = await _repo.GetAsync();
            Assert.Equal(2, allJobs.Count);
            Assert.Contains("Task 1", allJobs.Select(j => j.Name));
            Assert.Contains("Task 3", allJobs.Select(j => j.Name));
            Assert.DoesNotContain("Task 2", allJobs.Select(j => j.Name));
        }

        [Fact]
        public async Task CreateAsync_WithNonExistentAuthor_ShouldThrowConstraintException()
        {
            var job = new Job { Name = "Test", AuthorId = 99999, AssigneeId = null, Status = JobStatus.Done, Commentary = "c", Priority = 10 };

            await Assert.ThrowsAsync<InvalidOperationException>(
                () => _repo.CreateAsync(job));
        }

        [Fact]
        public async Task CreateAsync_WithNonExistentAssignee_ShouldThrowConstraintException()
        {
            var author = new Employee { FirstName = "Test", LastName = "Author", Email = "test@test.com" };
            author.Id = await _employeesRepo.CreateAsync(author);
            var job = new Job { Name = "Test", AuthorId = author.Id, AssigneeId = 99999, Status = JobStatus.Done, Commentary = "c", Priority = 10 };

            await Assert.ThrowsAsync<InvalidOperationException>(
                () => _repo.CreateAsync(job));
        }

        [Fact]
        public async Task CreateAsync_WithBothNonExistentAuthors_ShouldThrowConstraintException()
        {
            var job = new Job { Name = "Test", AuthorId = 99999, AssigneeId = 88888, Status = JobStatus.Done, Commentary = "c", Priority = 10 };

            await Assert.ThrowsAsync<InvalidOperationException>(
                () => _repo.CreateAsync(job));
        }

        [Fact]
        public async Task GetByIdAsync_WithNonExistentId_ShouldThrowException()
        {
            await Assert.ThrowsAsync<KeyNotFoundException>(
                () => _repo.GetByIdAsync(999));
        }

        [Fact]
        public async Task UpdateAsync_WithNonExistentAssignee_ShouldThrowConstraintException()
        {
            var author = new Employee { FirstName = "Test", LastName = "Author", Email = "test@test.com" };
            var authorId = await _employeesRepo.CreateAsync(author);
            var job = new Job { Name = "Test Task", AuthorId = authorId, AssigneeId = authorId, Status = JobStatus.Done, Commentary = "Test", Priority = 1 };
            job.Id = await _repo.CreateAsync(job);
            job.AssigneeId = 99999;

            await Assert.ThrowsAsync<InvalidOperationException>(
                () => _repo.UpdateAsync(job));
        }

        [Fact]
        public async Task UpdateAsync_WithNonExistentAuthor_ShouldThrowConstraintException()
        {
            var author = new Employee { FirstName = "Test", LastName = "Author", Email = "test@test.com" };
            var authorId = await _employeesRepo.CreateAsync(author);
            var assignee = new Employee { FirstName = "Assignee", LastName = "Last", Email = "assignee@test.com" };
            var assigneeId = await _employeesRepo.CreateAsync(assignee);
            var job = new Job { Name = "Test Task", AuthorId = authorId, AssigneeId = assigneeId, Status = JobStatus.Done, Commentary = "Test", Priority = 1 };
            var jobId = await _repo.CreateAsync(job);
            job.Id = jobId;
            job.AuthorId = 99999;

            await Assert.ThrowsAsync<InvalidOperationException>(
                () => _repo.UpdateAsync(job));

        }

        [Fact]
        public async Task UpdateAsync_WithAssigneeIdSetToNull_ShouldThrowConstraintException()
        {
            var author = new Employee { FirstName = "Test", LastName = "Author", Email = "test@test.com" };
            var authorId = await _employeesRepo.CreateAsync(author);
            var assignee = new Employee { FirstName = "Assignee", LastName = "Last", Email = "assignee@test.com" };
            var assigneeId = await _employeesRepo.CreateAsync(assignee);
            var job = new Job { Name = "Test Task", AuthorId = authorId, AssigneeId = assigneeId, Status = JobStatus.Done, Commentary = "Test", Priority = 1 };
            var jobId = await _repo.CreateAsync(job);

            await _employeesRepo.DeleteAsync(assigneeId);
            var cjob = await _repo.GetByIdAsync(jobId);

            Assert.Equal(cjob.AssigneeId, null);
        }

        [Fact]
        public async Task DeleteAsync_WithNonExistentAuthor_ShouldThrowConstraintException()
        {
            var author = new Employee { FirstName = "Test", LastName = "Author", Email = "test@test.com" };
            var authorId = await _employeesRepo.CreateAsync(author);
            var job = new Job { Name = "Test Task", AuthorId = authorId, AssigneeId = authorId, Status = JobStatus.Done, Commentary = "Test", Priority = 1 };
            var jobId = await _repo.CreateAsync(job);

            var exception = await Assert.ThrowsAsync<InvalidOperationException>(() => _employeesRepo.DeleteAsync(authorId));
        }

        [Fact]
        public async Task UpdateEmployeeAsync_ShouldNotChangeAssignedJobs()
        {
            var author = new Employee { FirstName = "Author", LastName = "Last", Email = "author@test.com" };
            author.Id = await _employeesRepo.CreateAsync(author);
            var assignee = new Employee { FirstName = "OldAssignee", LastName = "Last", Email = "oldassignee@test.com" };
            assignee.Id = await _employeesRepo.CreateAsync(assignee);
            var job = new Job { Name = "Test Task", AuthorId = author.Id, AssigneeId = assignee.Id, Status = JobStatus.Done, Commentary = "Test", Priority = 1 };
            var jobId = await _repo.CreateAsync(job);
            assignee.FirstName = "NewFirst";

            await _employeesRepo.UpdateAsync(assignee);

            var jobAfterUpdate = await _repo.GetByIdAsync(jobId);
            Assert.NotNull(jobAfterUpdate);
            Assert.Equal(assignee.Id, jobAfterUpdate.AssigneeId); 
            Assert.Equal("Test Task", jobAfterUpdate.Name); 
            Assert.Equal(JobStatus.Done, jobAfterUpdate.Status); 
        }

        [Fact]
        public async Task UpdateAuthor_ShouldNotChangeJobData()
        {
            var author = new Employee { FirstName = "OldAuthor", LastName = "Last", Email = "old@test.com" };
            author.Id = await _employeesRepo.CreateAsync(author);
            var assignee = new Employee { FirstName = "Assignee", LastName = "Last", Email = "assignee@test.com" };
            assignee.Id = await _employeesRepo.CreateAsync(assignee);
            var job = new Job { Name = "Test Task", AuthorId = author.Id, AssigneeId = assignee.Id, Status = JobStatus.Done, Commentary = "Test", Priority = 1 };
            var jobId = await _repo.CreateAsync(job);
            author.FirstName = "NewAuthor";

            await _employeesRepo.UpdateAsync(author);
            var jobAfterUpdate = await _repo.GetByIdAsync(jobId);

            Assert.NotNull(jobAfterUpdate);
            Assert.Equal(author.Id, jobAfterUpdate.AuthorId);
            Assert.Equal("Test Task", jobAfterUpdate.Name);
            Assert.Equal(JobStatus.Done, jobAfterUpdate.Status);
            Assert.Equal("Test", jobAfterUpdate.Commentary);
        }
    }
}
