using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FluentStep.DAL.Models
{
    public class UserLevel
    {
        public int UserId { get; set; }
        public int LevelId { get; set; }
        public DateTime EnrolledAt { get; set; } = DateTime.Now;

        public User User { get; set; }
        public Level Level { get; set; }
    }
}
