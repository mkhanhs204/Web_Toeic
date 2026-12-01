using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FluentStep.DAL.Models
{
    public class Question
    {
        public int Id { get; set; }
        public int Test_Id { get; set; }
        public string Question_Text { get; set; }

        // Navigation
        public Test Test { get; set; }
        public ICollection<Answer> Answers { get; set; }
    }

}
