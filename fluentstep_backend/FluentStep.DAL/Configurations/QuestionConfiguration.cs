using FluentStep.DAL.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FluentStep.DAL.Configurations;

public class QuestionConfiguration : IEntityTypeConfiguration<Question>
{
    public void Configure(EntityTypeBuilder<Question> builder)
    {
        builder.ToTable("Questions");
        builder.HasKey(q => q.Id);

        builder.Property(q => q.QuestionText).HasMaxLength(1000);
        builder.Property(q => q.AudioUrl).HasMaxLength(500);
        builder.Property(q => q.ImageUrl).HasMaxLength(500);

        builder.HasOne(q => q.QuestionGroup)
            .WithMany(g => g.Questions)
            .HasForeignKey(q => q.QuestionGroupId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasQueryFilter(q => !q.QuestionGroup.Test.IsDeleted);

        builder.HasIndex(q => new { q.QuestionGroupId, q.QuestionNumber })
            .HasDatabaseName("IX_Questions_GroupId_Number");
    }
}
