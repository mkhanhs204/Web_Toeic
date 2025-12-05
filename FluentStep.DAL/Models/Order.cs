namespace FluentStep.DAL.Models
{
    public class Order
    {
        public int Id { get; set; }

        public int UserId { get; set; }
        public int LevelId { get; set; }

        public decimal Amount { get; set; }

        public string OrderCode { get; set; } = "";   // ⭐ BẮT BUỘC

        public string Status { get; set; } = "Pending";

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        // navigation
        public User User { get; set; }
        public Level Level { get; set; }
    }

}
