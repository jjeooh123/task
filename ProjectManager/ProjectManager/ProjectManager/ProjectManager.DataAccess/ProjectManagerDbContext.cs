using Microsoft.EntityFrameworkCore;
using ProjectManager.DataAccess.Entities;
using ProjectManager.ProjectManager.DataAccess.Entities;

namespace ProjectManager.DataAccess
{
    public class ProjectManagerDbContext : DbContext
    {
        public ProjectManagerDbContext(DbContextOptions options) : base(options) { }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Manager (1:N)
            modelBuilder.Entity<ProjectEntity>()
                .HasOne(x => x.Manager)
                .WithMany()
                .HasForeignKey(x => x.ManagerId)
                .OnDelete(DeleteBehavior.Restrict);

            // Projects:Employees (N:N) 
            modelBuilder.Entity<ProjectEntity>()
                .HasMany(x => x.employeeEntities)
                .WithMany(x => x.projectEntities);

            modelBuilder.Entity<EmployeeEntity>()
                .HasIndex(x => x.Email)
                .IsUnique();

            // Job : Employees (1:1) (author)
            modelBuilder.Entity<JobEntity>()
                .HasOne(x => x.Author)
                .WithMany()
                .HasForeignKey(x => x.AuthorId)
                .IsRequired(true)
                .OnDelete(DeleteBehavior.Restrict);


            // Job : Employees (N:1) (Assignee)
            modelBuilder.Entity<JobEntity>()
                .HasOne(x => x.Assignee)
                .WithMany(x => x.AssignedJobs)
                .HasForeignKey(x => x.AssigneeId)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.SetNull);
        }

        public DbSet<EmployeeEntity> Employees { get; set; }
        public DbSet<ProjectEntity> Projects { get; set; }
        public DbSet<JobEntity> Jobs { get; set; }

    }
}
