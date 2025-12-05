using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FluentStep.DAL.Models
{public class Section
    {
        public int Id { get; set; }
        public int Lesson_Id { get; set; }
        public string Title { get; set; }
        public string Video_Url { get; set; } 
        public string Theory_Content { get; set; } 
        public int Sort_Order { get; set; } 
        public int Duration { get; set; } 

        // Navigation
        public Lesson Lesson { get; set; }
    }
}
