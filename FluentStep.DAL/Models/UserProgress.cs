using FluentStep.DAL.Models;

public class UserProgress
{
    public int Id { get; set; }

    public int User_Id { get; set; }
    public int Course_Id { get; set; }
    public int? Level_Id { get; set; }
    public int Lesson_Id { get; set; }
    public int Section_Id { get; set; }

    public bool Is_Completed { get; set; }
    public double? Progress_Percent { get; set; } // dùng cho video: 0–100%

    public TimeSpan? Playback_Position { get; set; } // user xem video tới đâu

    public DateTime Started_At { get; set; } = DateTime.UtcNow;
    public DateTime Last_Updated { get; set; } = DateTime.UtcNow;
    public DateTime? Completed_At { get; set; }

    // Navigation
    public User User { get; set; }
    public Course Course { get; set; }
    public Level Level { get; set; }
    public Lesson Lesson { get; set; }
    public Section Section { get; set; }
}
