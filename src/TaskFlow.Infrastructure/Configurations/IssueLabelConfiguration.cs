using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TaskFlow.Domain.Entities;

namespace TaskFlow.Infrastructure.Configurations;

public sealed class IssueLabelConfiguration : IEntityTypeConfiguration<IssueLabel>
{
    public void Configure(EntityTypeBuilder<IssueLabel> builder)
    {
        builder.ToTable("IssueLabels");

        builder.HasKey(issueLabel => new { issueLabel.IssueId, issueLabel.LabelId });

        builder.HasIndex(issueLabel => new { issueLabel.IssueId, issueLabel.LabelId })
            .IsUnique();
    }
}
