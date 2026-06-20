using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TaskFlow.Domain.Entities;

namespace TaskFlow.Infrastructure.Configurations;

public sealed class LabelConfiguration : IEntityTypeConfiguration<Label>
{
    public void Configure(EntityTypeBuilder<Label> builder)
    {
        builder.ToTable("Labels");

        builder.HasKey(label => label.Id);

        builder.Property(label => label.Name)
            .IsRequired()
            .HasMaxLength(40);

        builder.Property(label => label.Color)
            .IsRequired()
            .HasMaxLength(7);

        builder.HasIndex(label => new { label.ProjectId, label.Name })
            .IsUnique();

        builder.HasMany(label => label.IssueLabels)
            .WithOne(issueLabel => issueLabel.Label)
            .HasForeignKey(issueLabel => issueLabel.LabelId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
