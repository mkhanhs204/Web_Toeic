using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Net.Mime.MediaTypeNames;

namespace FluentStep.DAL.Models
{
    public class Level
    {
        public int Id { get; set; }
        public int Course_Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public int Difficulty { get; set; }
        public int Price { get; set; }
        public int Sort_Order { get; set; }

        public bool Is_Active { get; set; }
        // Navigation
        public Course Course { get; set; }
        public ICollection<Lesson> Lessons { get; set; }
        public ICollection<Test> Tests { get; set; }
        public ICollection<UserLevel> UserLevels { get; set; } = new List<UserLevel>();

        
    }

}
