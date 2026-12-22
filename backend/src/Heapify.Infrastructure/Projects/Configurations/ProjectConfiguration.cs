using Heapify.Application.Projects.Constants;
using Heapify.Domain.Projects.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Heapify.Infrastructure.Projects.Configurations;

internal sealed class ProjectConfiguration : IEntityTypeConfiguration<Project>
{
    public void Configure(EntityTypeBuilder<Project> builder)
    {
        builder.HasKey(p => p.Id);

        builder.Property(p => p.Id)
            .ValueGeneratedNever();

        builder.Property(p => p.Name)
            .IsRequired()
            .HasMaxLength(ProjectConstants.MaximumNameLength);

        builder.Property(p => p.NextNumber)
            .IsRequired()
            .HasDefaultValue(1);

        builder.HasIndex(p => p.Name);
    }
}