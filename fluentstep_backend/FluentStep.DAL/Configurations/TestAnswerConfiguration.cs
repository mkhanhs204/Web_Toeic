using FluentStep.DAL.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FluentStep.DAL.Configurations;

public class TestAnswerConfiguration : IEntityTypeConfiguration<TestAnswer>
{
    public void Configure(EntityTypeBuilder<TestAnswer> builder)
    {
        builder.ToTable("TestAnswers");
        builder.HasKey(ta => ta.Id);
        builder.Property(ta => ta.TextAnswer).HasMaxLength(500);

        builder.HasOne(ta => ta.TestResult)
            .WithMany(tr => tr.TestAnswers)
            .HasForeignKey(ta => ta.TestResultId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(ta => ta.Question)
            .WithMany()
            .HasForeignKey(ta => ta.QuestionId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(ta => ta.SelectedAnswer)
            .WithMany()
            .HasForeignKey(ta => ta.SelectedAnswerId)
            .IsRequired(false)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasQueryFilter(ta => !ta.TestResult.User.IsDeleted && !ta.TestResult.Test.IsDeleted);

        builder.HasIndex(ta => new { ta.TestResultId, ta.QuestionId })
            .IsUnique()
            .HasDatabaseName("UX_TestAnswers_ResultId_QuestionId");
    }
}
