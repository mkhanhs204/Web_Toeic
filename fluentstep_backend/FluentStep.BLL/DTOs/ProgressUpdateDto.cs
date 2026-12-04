using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FluentStep.BLL.DTOs
{
    public class ProgressUpdateDto
    {
        public int UserId { get; set; }
        public int CourseId { get; set; }
        public int? LevelId { get; set; }
        public int LessonId { get; set; }
        public int SectionId { get; set; }

        public bool IsCompleted { get; set; }
        public double? ProgressPercent { get; set; }  // 0–100
        public string? PlaybackPosition { get; set; } // video time as string "hh:mm:ss" or "mm:ss"
        
        // Helper method to convert string to TimeSpan
        public TimeSpan? GetPlaybackPositionAsTimeSpan()
        {
            if (string.IsNullOrWhiteSpace(PlaybackPosition))
                return null;

            var trimmed = PlaybackPosition.Trim();

            // Check numeric seconds BEFORE TimeSpan.TryParse, because TimeSpan.TryParse("95") parses "95" as 95 days.
            if (!trimmed.Contains(':') && double.TryParse(trimmed, out double seconds))
                return TimeSpan.FromSeconds(seconds);

            // Try parsing as "hh:mm:ss" or "mm:ss"
            if (TimeSpan.TryParse(trimmed, out TimeSpan result))
                return result;

            return null;
        }
    }
}
