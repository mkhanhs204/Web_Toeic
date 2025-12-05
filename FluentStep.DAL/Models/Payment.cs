using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FluentStep.DAL.Models
{
    public class Payment
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public int LevelId { get; set; }
        public long Amount { get; set; }
        public string TransactionNo { get; set; }
        public string BankCode { get; set; }
        public string Status { get; set; }
        public DateTime CreatedDate { get; set; }
    }

}
