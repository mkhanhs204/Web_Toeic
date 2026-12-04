using FluentStep.DAL.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FluentStep.DAL.Configurations;

public class UserSectionProgressConfiguration : IEntityTypeConfiguration<UserSectionProgress>
{
    public void Configure(EntityTypeBuilder<UserSectionProgress> builder)
    {
        builder.ToTable("UserSectionProgresses");
        builder.HasKey(up => new { up.UserId, up.SectionId });

        builder.Property(up => up.ProgressPercent).HasPrecision(5, 2);

        builder.HasOne(up => up.User)
            .WithMany(u => u.SectionProgresses)
            .HasForeignKey(up => up.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(up => up.Section)
            .WithMany(s => s.UserProgresses)
            .HasForeignKey(up => up.SectionId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasQueryFilter(up => !up.User.IsDeleted && !up.Section.IsDeleted);

        // Covering Index: tính % tiến độ khóa học mà không cần Key Lookup
        builder.HasIndex(up => new { up.UserId, up.IsCompleted })
            .IncludeProperties(up => new { up.SectionId, up.CompletedAt })
            .HasDatabaseName("IX_UserSectionProgresses_UserId_Completed");
    }
}
