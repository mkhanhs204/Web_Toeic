namespace FluentStep.Shared.Constants;

public static class CacheKeys
{
    public const string CoursesAll = "courses:all";
    public const string FirstCourseDetails = "courses:first:details";
    public const string LevelsAll = "levels:all";
    public const string TestsAll = "tests:all";

    public static string CoursesByExamType(string examType) => $"courses:{examType.ToLowerInvariant()}:published";
    public static string CourseDetail(int courseId) => $"courses:{courseId}:details";
    public static string LevelsByCourse(int courseId) => $"levels:course:{courseId}";
    public static string TestDetail(int testId) => $"tests:{testId}:detail";
    public static string ToeicTestView(int testId) => $"tests:{testId}:toeic";
    public static string RefreshToken(string tokenHash) => $"rt:{tokenHash}";
}
