namespace FluentStep.Shared.Enums;

public enum ExamType
{
    Toeic = 1,
    Ielts = 2
}

public enum SkillType
{
    General = 0,
    Grammar = 1,
    Vocabulary = 2,
    Listening = 3,
    Reading = 4,
    Writing = 5,
    Speaking = 6
}

public enum SectionType
{
    Video = 1,
    Theory = 2,
    Vocabulary = 3,
    Practice = 4
}

public enum TestType
{
    LessonPractice = 1,
    LevelCheckpoint = 2,
    MiniTest = 3,
    FullTest = 4
}

public enum TestAttemptMode
{
    FullTest = 1,
    PartPractice = 2,
    LessonPractice = 3
}

public enum QuestionType
{
    SingleChoice = 1,
    FillInBlank = 2,
    Essay = 3,
    SpeakingPrompt = 4
}

public enum LevelProgressStatus
{
    Locked = 0,
    InProgress = 1,
    Completed = 2
}
