using FluentStep.DAL.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FluentStep.DAL.Configurations;

public class TestConfiguration : IEntityTypeConfiguration<Test>
{
    public void Configure(EntityTypeBuilder<Test> builder)
    {
        builder.ToTable("Tests");
        builder.HasKey(t => t.Id);

        builder.Property(t => t.Title).IsRequired().HasMaxLength(250);
        builder.Property(t => t.Description).HasMaxLength(1000);
        builder.Property(t => t.DocumentUrl).HasMaxLength(500);

        builder.HasOne(t => t.Course)
            .WithMany(c => c.Tests)
            .HasForeignKey(t => t.CourseId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(t => t.Level)
            .WithMany(l => l.Tests)
            .HasForeignKey(t => t.LevelId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(t => t.Lesson)
            .WithMany(l => l.Tests)
            .HasForeignKey(t => t.LessonId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasQueryFilter(t => !t.IsDeleted);

        builder.HasIndex(t => new { t.ExamType, t.TestType, t.IsPublished })
            .HasFilter("[IsDeleted] = 0")
            .HasDatabaseName("IX_Tests_ExamType_TestType_Published");

        builder.HasIndex(t => t.LessonId)
            .HasFilter("[LessonId] IS NOT NULL AND [IsDeleted] = 0")
            .HasDatabaseName("IX_Tests_LessonId");

        builder.HasIndex(t => t.LevelId)
            .HasFilter("[LevelId] IS NOT NULL AND [IsDeleted] = 0")
            .HasDatabaseName("IX_Tests_LevelId");
    }
}
