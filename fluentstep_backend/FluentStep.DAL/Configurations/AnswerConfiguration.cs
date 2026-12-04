using FluentStep.DAL.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FluentStep.DAL.Configurations;

public class AnswerConfiguration : IEntityTypeConfiguration<Answer>
{
    public void Configure(EntityTypeBuilder<Answer> builder)
    {
        builder.ToTable("Answers");
        builder.HasKey(a => a.Id);

        builder.Property(a => a.OptionLabel).IsRequired().HasMaxLength(5);
        builder.Property(a => a.AnswerText).IsRequired().HasMaxLength(500);

        builder.HasOne(a => a.Question)
            .WithMany(q => q.Answers)
            .HasForeignKey(a => a.QuestionId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasQueryFilter(a => !a.Question.QuestionGroup.Test.IsDeleted);

        // Covering Index: chấm điểm không cần Key Lookup về bảng gốc
        builder.HasIndex(a => a.QuestionId)
            .IncludeProperties(a => new { a.OptionLabel, a.IsCorrect })
            .HasDatabaseName("IX_Answers_QuestionId");
    }
}
