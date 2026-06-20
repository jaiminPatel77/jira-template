using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TaskFlow.Domain.Entities;

namespace TaskFlow.Infrastructure.Configurations;

public sealed class IssueActivityConfiguration : IEntityTypeConfiguration<IssueActivity>
{
    public void Configure(EntityTypeBuilder<IssueActivity> builder)
    {
        builder.ToTable("IssueActivities");

        builder.HasKey(activity => activity.Id);

        builder.Property(activity => activity.OldValue)
            .HasMaxLength(500);

        builder.Property(activity => activity.NewValue)
            .HasMaxLength(500);

        builder.HasIndex(activity => new { activity.IssueId, activity.CreatedAt });
    }
}
