using FluentStep.DAL.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FluentStep.DAL.Configurations;

public class LessonConfiguration : IEntityTypeConfiguration<Lesson>
{
    public void Configure(EntityTypeBuilder<Lesson> builder)
    {
        builder.ToTable("Lessons");
        builder.HasKey(l => l.Id);

        builder.Property(l => l.Title).IsRequired().HasMaxLength(200);
        builder.Property(l => l.Description).HasMaxLength(1000);

        builder.HasOne(l => l.Level)
            .WithMany(lv => lv.Lessons)
            .HasForeignKey(l => l.LevelId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasQueryFilter(l => !l.IsDeleted);

        builder.HasIndex(l => new { l.LevelId, l.SortOrder })
            .HasFilter("[IsDeleted] = 0")
            .HasDatabaseName("IX_Lessons_LevelId_SortOrder");
    }
}
