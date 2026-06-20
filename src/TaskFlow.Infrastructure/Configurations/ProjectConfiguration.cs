using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TaskFlow.Domain.Entities;

namespace TaskFlow.Infrastructure.Configurations;

public sealed class ProjectConfiguration : IEntityTypeConfiguration<Project>
{
    public void Configure(EntityTypeBuilder<Project> builder)
    {
        builder.ToTable("Projects");

        builder.HasKey(project => project.Id);

        builder.Property(project => project.Name)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(project => project.Key)
            .IsRequired()
            .HasMaxLength(10);

        builder.Property(project => project.Description)
            .IsRequired()
            .HasMaxLength(1000);

        builder.HasIndex(project => project.Key)
            .IsUnique();

        builder.HasMany(project => project.Members)
            .WithOne(member => member.Project)
            .HasForeignKey(member => member.ProjectId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(project => project.Issues)
            .WithOne(issue => issue.Project)
            .HasForeignKey(issue => issue.ProjectId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(project => project.Labels)
            .WithOne(label => label.Project)
            .HasForeignKey(label => label.ProjectId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
