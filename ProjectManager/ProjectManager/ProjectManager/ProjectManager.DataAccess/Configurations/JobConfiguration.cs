using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProjectManager.ProjectManager.DataAccess.Entities;

namespace ProjectManager.ProjectManager.DataAccess.Configurations
{
    public class JobConfiguration : IEntityTypeConfiguration<JobEntity>
    {
        public void Configure(EntityTypeBuilder<JobEntity> builder)
        {
            builder.HasKey(x => x.Id);

            builder.Property(x => x.Name)
                .IsRequired()
                .HasMaxLength(200);

            builder.Property(x => x.Commentary)
                .IsRequired()
                .HasMaxLength(200);

            // TODO convert to native ENUM (Postgres)
            builder.Property(x => x.Status)
                .IsRequired();

            builder.Property(x => x.Priority)
                .IsRequired();
        }
    }
}
