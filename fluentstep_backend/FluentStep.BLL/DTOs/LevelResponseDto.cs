namespace FluentStep.BLL.DTOs
{
    public class LevelResponseDto
    {
        public int Id { get; set; }
        public int Course_Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public int Difficulty { get; set; }
        public int TargetScore { get; set; }
        public int Price { get; set; }
        public int Sort_Order { get; set; }
        public bool Is_Active { get; set; }
    }
}
