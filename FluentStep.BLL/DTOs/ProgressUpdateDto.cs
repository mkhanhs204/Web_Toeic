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
            if (string.IsNullOrEmpty(PlaybackPosition))
                return null;

            // Try parsing as "hh:mm:ss" or "mm:ss"
            if (TimeSpan.TryParse(PlaybackPosition, out TimeSpan result))
                return result;

            // Try parsing as seconds (if sent as number string)
            if (double.TryParse(PlaybackPosition, out double seconds))
                return TimeSpan.FromSeconds(seconds);

            return null;
        }
    }
}
