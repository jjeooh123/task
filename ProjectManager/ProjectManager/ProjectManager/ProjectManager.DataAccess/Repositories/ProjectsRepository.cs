using Microsoft.EntityFrameworkCore;
using ProjectManager.DataAccess.Entities;
using ProjectManager.ProjectManager.Application.Core.Models;
using ProjectManager.ProjectManager.DataAccess.Mappers;
using ProjectManager.ProjectManager.DataAccess.Repositories.Interfaces;
using ProjectManager.ProjectManager.Presentation.Controllers.Contracts.ProjectDTOs;

namespace ProjectManager.DataAccess.Repositories
{
    public class ProjectsRepository : IProjectsRepository
    {
        private ProjectManagerDbContext _context;
        public ProjectsRepository(ProjectManagerDbContext context)
        {
            _context = context;
        }

        public async Task<List<Project>> GetAsync()
        {
            var projectEntities = await _context.Projects
                .AsNoTracking()
                .Include(x => x.employeeEntities)
                .ToListAsync();

            return projectEntities.Select(x => ProjectMapper.ToDomain(x)).ToList();
        }

        public async Task<Project> GetByIdAsync(int id)
        {
            var projectEntity = await _context.Projects
                .AsNoTracking()
                .Include(x => x.employeeEntities)
                .FirstOrDefaultAsync(x => x.Id == id);

            if (projectEntity == null)
                throw new KeyNotFoundException($"Project {id} not found");

            return ProjectMapper.ToDomain(projectEntity);
        }

        public async Task<int> CreateAsync(Project project)
        {
            var projectEntity = ProjectMapper.ToEntity(project);
            var employees = await _context.Employees
                .Where(x => project.EmployeeIds.Contains(x.Id))
                .ToListAsync();


            projectEntity.employeeEntities = employees;

            try
            {
                await _context.AddAsync(projectEntity);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException ex)
            {
                throw new InvalidOperationException($"Project Manager : {project.ManagerId} not found or invalid data", ex);
            }

            return projectEntity.Id;
        }

        public async Task UpdateAsync(Project project)
        {
            var projectEntity = await _context.Projects
                .Include(x => x.employeeEntities)
                .FirstOrDefaultAsync(x => x.Id == project.Id);

            if (projectEntity != null)
            {
                projectEntity.employeeEntities = await _context.Employees
                    .Where(x => project.EmployeeIds.Contains(x.Id))
                    .ToListAsync();

                projectEntity.Name = project.Name;
                projectEntity.CustomerCompany = project.CustomerCompany;
                projectEntity.ContractorCompany = project.ContractorCompany;
                projectEntity.Priority = project.Priority;
                projectEntity.StartDate = project.StartDate;
                projectEntity.EndDate = project.EndDate;
                projectEntity.ManagerId = project.ManagerId;

                await _context.SaveChangesAsync();
            }
            else
            {
                throw new KeyNotFoundException($"Project {project.Id} not found");
            }
        }
        public async Task DeleteAsync(int id)
        {
            var affected = await _context.Projects
                .Where(x => x.Id == id)
                .ExecuteDeleteAsync();

            if (affected == 0)
                throw new KeyNotFoundException($"Project {id} not found");
        }
        public async Task AddEmployeeAsync(int employeeId, int projectId)
        {
            var employeeEntity = await _context.Employees
                .Include(x => x.projectEntities)
                .FirstOrDefaultAsync(x => x.Id == employeeId);

            if (employeeEntity == null)
                throw new KeyNotFoundException($"Employee {employeeId} not found");

            var projectEntity = await _context.Projects
                .FirstOrDefaultAsync(x => x.Id == projectId);

            if (projectEntity == null)
                throw new KeyNotFoundException($"Project {projectId} not found");

            if (employeeEntity.projectEntities.Any(p => p.Id == projectId))
                throw new InvalidOperationException("Employee already assigned to this project");


            employeeEntity.projectEntities.Add(projectEntity);
            await _context.SaveChangesAsync();
        }
        public async Task RemoveEmployeeAsync(int employeeId, int projectId)
        {
            var employeeEntity = await _context.Employees
                .Include(x => x.projectEntities)
                .FirstOrDefaultAsync(x => x.Id == employeeId);

            if (employeeEntity == null)
                throw new KeyNotFoundException($"Employee {employeeId} not found");

            var projectEntity = await _context.Projects
                .FirstOrDefaultAsync(x => x.Id == projectId);

            if (projectEntity == null)
                throw new KeyNotFoundException($"Project {projectId} not found");

            var existingProject = employeeEntity.projectEntities
                .FirstOrDefault(p => p.Id == projectId);

            if (existingProject == null)
                throw new InvalidOperationException("Employee is not assigned to this project");

            employeeEntity.projectEntities.Remove(projectEntity);
            await _context.SaveChangesAsync();
        }
        public async Task<List<Project>> GetAsync(ProjectQueryParams query)
        {
            var q = _context.Projects.AsQueryable();

            if (query.StartDateFrom.HasValue)
                q = q.Where(p => p.StartDate >= query.StartDateFrom.Value);

            if (query.StartDateTo.HasValue)
                q = q.Where(p => p.StartDate <= query.StartDateTo.Value);

            if (query.PriorityMin.HasValue)
                q = q.Where(p => p.Priority >= query.PriorityMin.Value);

            if (query.PriorityMax.HasValue)
                q = q.Where(p => p.Priority <= query.PriorityMax.Value);

            if (query.ManagerId.HasValue)
                q = q.Where(p => p.ManagerId == query.ManagerId.Value);

            q = ApplySorting(q, query);
            var projects = await q
                .AsNoTracking()
                .Include(x => x.employeeEntities)
                .Select(x => ProjectMapper.ToDomain(x))
                .ToListAsync();

            return projects;
        }

        private IQueryable<ProjectEntity> ApplySorting(IQueryable<ProjectEntity> q, ProjectQueryParams p)
        {
            bool asc = p.SortDirection.ToLower() == "asc";

            return p.SortField.ToLower() switch
            {
                "name" => asc ? q.OrderBy(x => x.Name) : q.OrderByDescending(x => x.Name),
                "priority" => asc ? q.OrderBy(x => x.Priority) : q.OrderByDescending(x => x.Priority),
                "startdate" => asc ? q.OrderBy(x => x.StartDate) : q.OrderByDescending(x => x.StartDate),
                _ => asc ? q.OrderBy(x => x.Id) : q.OrderByDescending(x => x.Id),
            };
        }
    }
}
