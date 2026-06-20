using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TaskFlow.Domain.Entities;

namespace TaskFlow.Infrastructure.Configurations;

public sealed class IssueConfiguration : IEntityTypeConfiguration<Issue>
{
    public void Configure(EntityTypeBuilder<Issue> builder)
    {
        builder.ToTable("Issues");

        builder.HasKey(issue => issue.Id);

        builder.Property(issue => issue.IssueKey)
            .IsRequired()
            .HasMaxLength(20);

        builder.Property(issue => issue.Title)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(issue => issue.Description)
            .IsRequired()
            .HasMaxLength(5000);

        builder.HasIndex(issue => new { issue.ProjectId, issue.IssueNumber })
            .IsUnique();

        builder.HasIndex(issue => new { issue.ProjectId, issue.IssueKey })
            .IsUnique();

        builder.HasIndex(issue => new { issue.ProjectId, issue.Status, issue.RankOrder });

        builder.HasIndex(issue => issue.AssigneeUserId);

        builder.HasIndex(issue => issue.ReporterUserId);

        builder.HasIndex(issue => issue.DueDate);

        builder.HasIndex(issue => issue.Priority);

        builder.HasMany(issue => issue.Comments)
            .WithOne(comment => comment.Issue)
            .HasForeignKey(comment => comment.IssueId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(issue => issue.Activities)
            .WithOne(activity => activity.Issue)
            .HasForeignKey(activity => activity.IssueId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(issue => issue.IssueLabels)
            .WithOne(issueLabel => issueLabel.Issue)
            .HasForeignKey(issueLabel => issueLabel.IssueId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
