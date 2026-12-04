using FluentStep.DAL.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FluentStep.DAL.Configurations;

public class UserLevelConfiguration : IEntityTypeConfiguration<UserLevel>
{
    public void Configure(EntityTypeBuilder<UserLevel> builder)
    {
        builder.ToTable("UserLevels");
        builder.HasKey(ul => new { ul.UserId, ul.LevelId });

        builder.HasOne(ul => ul.User)
            .WithMany(u => u.UserLevels)
            .HasForeignKey(ul => ul.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(ul => ul.Level)
            .WithMany(l => l.UserLevels)
            .HasForeignKey(ul => ul.LevelId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasQueryFilter(ul => !ul.User.IsDeleted && !ul.Level.IsDeleted);
    }
}
