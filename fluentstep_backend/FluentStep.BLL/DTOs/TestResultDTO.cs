namespace FluentStep.BLL.DTOs
{
    public class TestResultDTO
    {
        public int UserId { get; set; }
        public int TestId { get; set; }
        public float Score { get; set; }
        public DateTime SubmittedAt { get; set; }
        public List<AnswerDTO> Answers { get; set; } = new();

        // TOEIC Prep breakdown fields
        public int TotalQuestions { get; set; }
        public int CorrectCount { get; set; }
        public int ListeningCorrect { get; set; }
        public int ReadingCorrect { get; set; }
        public int ListeningScore { get; set; }
        public int ReadingScore { get; set; }
        public int TotalScore { get; set; }
        public bool IsPassed { get; set; }
    }

    public class AnswerDTO
    {
        public int QuestionId { get; set; }
        public int? AnswerId { get; set; }
        public string? TextAnswer { get; set; }
    }
}
