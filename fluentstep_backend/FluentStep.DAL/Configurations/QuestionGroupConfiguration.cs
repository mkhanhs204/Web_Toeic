using FluentStep.DAL.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FluentStep.DAL.Configurations;

public class QuestionGroupConfiguration : IEntityTypeConfiguration<QuestionGroup>
{
    public void Configure(EntityTypeBuilder<QuestionGroup> builder)
    {
        builder.ToTable("QuestionGroups");
        builder.HasKey(g => g.Id);

        builder.Property(g => g.Title).HasMaxLength(200);
        builder.Property(g => g.Directions).HasMaxLength(500);
        builder.Property(g => g.AudioUrl).HasMaxLength(500);
        builder.Property(g => g.ImageUrl).HasMaxLength(500);

        builder.HasOne(g => g.Test)
            .WithMany(t => t.QuestionGroups)
            .HasForeignKey(g => g.TestId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasQueryFilter(g => !g.Test.IsDeleted);

        builder.HasIndex(g => new { g.TestId, g.PartNumber, g.SortOrder })
            .HasDatabaseName("IX_QuestionGroups_TestId_Part_Sort");
    }
}
