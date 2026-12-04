using FluentStep.DAL.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FluentStep.DAL.Configurations;

public class TestResultConfiguration : IEntityTypeConfiguration<TestResult>
{
    public void Configure(EntityTypeBuilder<TestResult> builder)
    {
        builder.ToTable("TestResults");
        builder.HasKey(tr => tr.Id);

        builder.HasOne(tr => tr.User)
            .WithMany(u => u.TestResults)
            .HasForeignKey(tr => tr.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(tr => tr.Test)
            .WithMany(t => t.TestResults)
            .HasForeignKey(tr => tr.TestId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasQueryFilter(tr => !tr.User.IsDeleted && !tr.Test.IsDeleted);

        builder.HasIndex(tr => new { tr.UserId, tr.SubmittedAt })
            .IsDescending(false, true)
            .HasDatabaseName("IX_TestResults_UserId_SubmittedAt");

        builder.HasIndex(tr => new { tr.UserId, tr.TestId, tr.SubmittedAt })
            .IsDescending(false, false, true)
            .HasDatabaseName("IX_TestResults_UserId_TestId_SubmittedAt");
    }
}
