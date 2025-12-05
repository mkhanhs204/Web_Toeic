using FluentStep.DAL.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;

namespace FluentStep.DAL.Data
{
    public class FsaDbContext : DbContext
    {
        public FsaDbContext(DbContextOptions<FsaDbContext> options) : base(options)
        {
        }

        public DbSet<User> Users { get; set; }
        public DbSet<Course> Courses { get; set; }
        public DbSet<Level> Levels { get; set; }
        public DbSet<Lesson> Lessons { get; set; }
        public DbSet<Test> Tests { get; set; }
        public DbSet<Question> Questions { get; set; }
        public DbSet<Answer> Answers { get; set; }
        public DbSet<UserProgress> UserProgresses { get; set; }
        public DbSet<TestResult> TestResults { get; set; }
        public DbSet<TestAnswer> TestAnswers { get; set; }
        public DbSet<UserLevel> UserLevels { get; set; }
        public DbSet<Section> Sections { get; set; }
        public DbSet<Payment> Payments { get; set; }
        public DbSet<CardPayment> CardPayments { get; set; }
        public DbSet<Order> Orders { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Composite key UserProgress - Changed to (User_Id, Section_Id) to track progress per section
            modelBuilder.Entity<UserProgress>()
                .HasKey(up => new { up.User_Id, up.Section_Id });
            
            // Id is not part of primary key, so ignore it or make it computed
            // Since we use composite key, Id can be ignored or set as non-identity
            modelBuilder.Entity<UserProgress>()
                .Property(up => up.Id)
                .ValueGeneratedNever(); // Don't auto-generate, we don't use it as key

            // Level -> Course
            modelBuilder.Entity<Level>()
                .HasOne(l => l.Course)
                .WithMany(c => c.Levels)
                .HasForeignKey(l => l.Course_Id)
                .OnDelete(DeleteBehavior.Restrict);

            // Lesson -> Level
            modelBuilder.Entity<Lesson>()
                .HasOne(l => l.Level)
                .WithMany(lv => lv.Lessons)
                .HasForeignKey(l => l.Level_Id)
                .OnDelete(DeleteBehavior.Restrict);

            // Question -> Test
            modelBuilder.Entity<Question>()
                .HasOne(q => q.Test)
                .WithMany(t => t.Questions)
                .HasForeignKey(q => q.Test_Id)
                .OnDelete(DeleteBehavior.Restrict);

            // Answer -> Question
            modelBuilder.Entity<Answer>()
                .HasOne(a => a.Question)
                .WithMany(q => q.Answers)
                .HasForeignKey(a => a.Question_Id)
                .OnDelete(DeleteBehavior.Restrict);

            // UserProgress -> User
            modelBuilder.Entity<UserProgress>()
                .HasOne(up => up.User)
                .WithMany(u => u.UserProgresses)
                .HasForeignKey(up => up.User_Id)
                .OnDelete(DeleteBehavior.Restrict);

            // UserProgress -> Lesson
            modelBuilder.Entity<UserProgress>()
                .HasOne(up => up.Lesson)
                .WithMany(l => l.UserProgresses)
                .HasForeignKey(up => up.Lesson_Id)
                .OnDelete(DeleteBehavior.Restrict);

            // TestResult -> User
            modelBuilder.Entity<TestResult>()
                .HasOne(tr => tr.User)
                .WithMany(u => u.TestResults)
                .HasForeignKey(tr => tr.User_Id)
                .OnDelete(DeleteBehavior.Restrict);

            // TestResult -> Test
            modelBuilder.Entity<TestResult>()
                .HasOne(tr => tr.Test)
                .WithMany(t => t.TestResults)
                .HasForeignKey(tr => tr.Test_Id)
                .OnDelete(DeleteBehavior.Restrict);

            // TestAnswer -> TestResult
            modelBuilder.Entity<TestAnswer>()
                .HasOne(ta => ta.TestResult)
                .WithMany(tr => tr.TestAnswers)
                .HasForeignKey(ta => ta.Result_Id)
                .OnDelete(DeleteBehavior.Restrict);

            // TestAnswer -> Question
            modelBuilder.Entity<TestAnswer>()
                .HasOne(ta => ta.Question)
                .WithMany()
                .HasForeignKey(ta => ta.Question_Id)
                .OnDelete(DeleteBehavior.Restrict);

            // TestAnswer -> Answer
            modelBuilder.Entity<TestAnswer>()
                .HasOne(ta => ta.Answer)
                .WithMany()
                .HasForeignKey(ta => ta.Answer_Id)
                .OnDelete(DeleteBehavior.Restrict);

            // UserLevel
            modelBuilder.Entity<UserLevel>()
                .HasKey(ul => new { ul.UserId, ul.LevelId });

            modelBuilder.Entity<UserLevel>()
                .HasOne(ul => ul.User)
                .WithMany(u => u.UserLevels)
                .HasForeignKey(ul => ul.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<UserLevel>()
                .HasOne(ul => ul.Level)
                .WithMany(l => l.UserLevels)
                .HasForeignKey(ul => ul.LevelId)
                .OnDelete(DeleteBehavior.Restrict);

            // Section -> Lesson
            modelBuilder.Entity<Section>()
                .HasOne(s => s.Lesson)
                .WithMany(l => l.Sections)
                .HasForeignKey(s => s.Lesson_Id)
                .OnDelete(DeleteBehavior.Restrict);

            // UserProgress -> Course
            modelBuilder.Entity<UserProgress>()
                .HasOne(up => up.Course)
                .WithMany()
                .HasForeignKey(up => up.Course_Id)
                .OnDelete(DeleteBehavior.Restrict);

            // UserProgress -> Level
            modelBuilder.Entity<UserProgress>()
                .HasOne(up => up.Level)
                .WithMany()
                .HasForeignKey(up => up.Level_Id)
                .OnDelete(DeleteBehavior.Restrict);

            // UserProgress -> Section
            modelBuilder.Entity<UserProgress>()
                .HasOne(up => up.Section)
                .WithMany()
                .HasForeignKey(up => up.Section_Id)
                .OnDelete(DeleteBehavior.Restrict);

            // Decimal precision to avoid truncation warnings
            modelBuilder.Entity<CardPayment>()
                .Property(p => p.Amount)
                .HasPrecision(18, 2);

            modelBuilder.Entity<Order>()
                .Property(o => o.Amount)
                .HasPrecision(18, 2);

            // Order has no cascade delete
            modelBuilder.Entity<Order>()
                .HasKey(o => o.Id);
        }
    }
}