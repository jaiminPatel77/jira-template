using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TaskFlow.Domain.Entities;

namespace TaskFlow.Infrastructure.Configurations;

public sealed class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.ToTable("Users");

        builder.HasKey(user => user.Id);

        builder.Property(user => user.FullName)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(user => user.Email)
            .IsRequired()
            .HasMaxLength(256);

        builder.Property(user => user.PasswordHash)
            .IsRequired()
            .HasMaxLength(500);

        builder.Property(user => user.AvatarUrl)
            .HasMaxLength(500);

        builder.HasIndex(user => user.Email)
            .IsUnique();

        builder.HasMany(user => user.OwnedProjects)
            .WithOne(project => project.OwnerUser)
            .HasForeignKey(project => project.OwnerUserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(user => user.ReportedIssues)
            .WithOne(issue => issue.ReporterUser)
            .HasForeignKey(issue => issue.ReporterUserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(user => user.AssignedIssues)
            .WithOne(issue => issue.AssigneeUser)
            .HasForeignKey(issue => issue.AssigneeUserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(user => user.Comments)
            .WithOne(comment => comment.User)
            .HasForeignKey(comment => comment.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(user => user.Activities)
            .WithOne(activity => activity.User)
            .HasForeignKey(activity => activity.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(user => user.ProjectMembers)
            .WithOne(member => member.User)
            .HasForeignKey(member => member.UserId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
