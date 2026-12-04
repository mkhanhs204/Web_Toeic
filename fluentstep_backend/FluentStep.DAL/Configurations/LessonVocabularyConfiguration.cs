using FluentStep.DAL.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FluentStep.DAL.Configurations;

public class LessonVocabularyConfiguration : IEntityTypeConfiguration<LessonVocabulary>
{
    public void Configure(EntityTypeBuilder<LessonVocabulary> builder)
    {
        builder.ToTable("LessonVocabularies");
        builder.HasKey(v => v.Id);

        builder.Property(v => v.Word).IsRequired().HasMaxLength(100);
        builder.Property(v => v.Phonetic).HasMaxLength(100);
        builder.Property(v => v.PartOfSpeech).HasMaxLength(30);
        builder.Property(v => v.MeaningVi).IsRequired().HasMaxLength(300);
        builder.Property(v => v.ExampleSentence).HasMaxLength(500);
        builder.Property(v => v.AudioUrl).HasMaxLength(500);

        builder.HasOne(v => v.Lesson)
            .WithMany(l => l.Vocabularies)
            .HasForeignKey(v => v.LessonId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasQueryFilter(v => !v.Lesson.IsDeleted);

        builder.HasIndex(v => new { v.LessonId, v.SortOrder })
            .HasDatabaseName("IX_LessonVocabularies_LessonId_SortOrder");
    }
}
