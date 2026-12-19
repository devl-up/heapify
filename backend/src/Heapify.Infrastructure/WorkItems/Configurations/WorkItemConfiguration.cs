using Heapify.Domain.Projects.Entities;
using Heapify.Domain.WorkItems.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Heapify.Infrastructure.WorkItems.Configurations;

internal sealed class WorkItemConfiguration : IEntityTypeConfiguration<WorkItem>
{
    public void Configure(EntityTypeBuilder<WorkItem> builder)
    {
        builder.HasKey(w => w.Id);

        builder.Property(w => w.Id)
            .ValueGeneratedNever();

        builder.Property(w => w.Number)
            .IsRequired();

        builder.Property(w => w.Title)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(w => w.Description)
            .HasMaxLength(10_000);

        builder.HasOne<Project>()
            .WithMany()
            .HasForeignKey(w => w.ProjectId)
            .IsRequired()
            .OnDelete(DeleteBehavior.Cascade);

        // Numbers are unique per project. The index also serves lookups by project.
        builder.HasIndex(w => new { w.ProjectId, w.Number })
            .IsUnique();
    }
}
