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
        }

        public DbSet<EmployeeEntity> Employees { get; set; }
        public DbSet<ProjectEntity> Projects { get; set; }
        public DbSet<JobEntity> Jobs { get; set; }

    }
}
