using System;

namespace FluentStep.DAL.Models
{
    public class CardPayment
    {
        public int Id { get; set; }
        public string CardNumber { get; set; }
        public string CardHolder { get; set; }
        public string Expire { get; set; } // MM/YY
        public string CVV { get; set; }
        public string OTP { get; set; }
        public decimal Amount { get; set; }

        // Map to order/level/user if needed
        public int? OrderId { get; set; }
        public Order Order { get; set; }
    }

}
