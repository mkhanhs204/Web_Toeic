using FluentStep.DAL.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FluentStep.DAL.Configurations;

public class SectionConfiguration : IEntityTypeConfiguration<Section>
{
    public void Configure(EntityTypeBuilder<Section> builder)
    {
        builder.ToTable("Sections");
        builder.HasKey(s => s.Id);

        builder.Property(s => s.Title).IsRequired().HasMaxLength(200);
        builder.Property(s => s.VideoUrl).HasMaxLength(500);
        builder.Property(s => s.DocumentUrl).HasMaxLength(500);

        builder.HasOne(s => s.Lesson)
            .WithMany(l => l.Sections)
            .HasForeignKey(s => s.LessonId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(s => s.PracticeTest)
            .WithMany()
            .HasForeignKey(s => s.PracticeTestId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasQueryFilter(s => !s.IsDeleted);

        builder.HasIndex(s => new { s.LessonId, s.SortOrder })
            .HasFilter("[IsDeleted] = 0")
            .HasDatabaseName("IX_Sections_LessonId_SortOrder");
    }
}
