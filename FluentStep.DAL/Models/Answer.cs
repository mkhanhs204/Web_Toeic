using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FluentStep.DAL.Models
{
    public class Answer
    {
        public int Id { get; set; }
        public int Question_Id { get; set; }
        public string Answer_Text { get; set; }
        public bool Is_Correct { get; set; }

        // Navigation
        public Question Question { get; set; }
    }

}
