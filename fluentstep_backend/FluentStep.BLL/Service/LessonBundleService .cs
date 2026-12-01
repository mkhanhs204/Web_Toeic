using FluentStep.BLL.DTOs;
using FluentStep.BLL.IService;
using FluentStep.DAL.Models;
using System;
using Microsoft.EntityFrameworkCore;
using FluentStep.DAL.Data;

public class LessonBundleService : ILessonBundleService
{
    private readonly FsaDbContext _context;

    public LessonBundleService(FsaDbContext context)
    {
        _context = context;
    }

    public async Task<int> CreateLessonBundleAsync(CreateLessonBundleDto dto)
    {
        using var transaction = await _context.Database.BeginTransactionAsync();
        try
        {
            // 1️⃣ Tạo Lesson
            int maxSortLesson = await _context.Lessons
                .Where(l => l.Level_Id == dto.Level_Id)
                .MaxAsync(l => (int?)l.Sort_Order) ?? 0;

            var lesson = new Lesson
            {
                Level_Id = dto.Level_Id,
                Title = dto.Title,
                Sort_Order = maxSortLesson + 1
            };

            _context.Lessons.Add(lesson);
            await _context.SaveChangesAsync(); // cần save để có lesson.Id

            // 2️⃣ Tạo Sections nếu có
            if (dto.Sections != null && dto.Sections.Count > 0)
            {
                var sections = dto.Sections.Select((s, index) => new Section
                {
                    Lesson_Id = lesson.Id,
                    Title = s.Title,
                    Video_Url = s.Video_Url,
                    Theory_Content = s.Theory_Content,
                    Duration = s.Duration,
                    Sort_Order = index + 1 // tự động theo thứ tự input
                }).ToList();

                _context.Sections.AddRange(sections);
                await _context.SaveChangesAsync();
            }

            await transaction.CommitAsync();
            return lesson.Id;
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }
}
