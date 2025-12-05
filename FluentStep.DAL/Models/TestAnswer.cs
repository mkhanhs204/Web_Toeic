using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FluentStep.DAL.Models
{
    public class TestAnswer
    {
        public int Id { get; set; }
        public int Result_Id { get; set; }
        public int Question_Id { get; set; }
        public int Answer_Id { get; set; }

        // Navigation
        public TestResult TestResult { get; set; }
        public Question Question { get; set; }
        public Answer Answer { get; set; }
    }

}
