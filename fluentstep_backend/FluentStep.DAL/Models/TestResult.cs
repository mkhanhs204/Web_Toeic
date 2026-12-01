using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FluentStep.DAL.Models
{
    public class TestResult
    {
        public int Id { get; set; }
        public int User_Id { get; set; }
        public int Test_Id { get; set; }
        public float Score { get; set; }
        public DateTime Submitted_At { get; set; } = DateTime.Now;

        // Navigation
        public User User { get; set; }
        public Test Test { get; set; }
        public ICollection<TestAnswer> TestAnswers { get; set; }
    }

}
