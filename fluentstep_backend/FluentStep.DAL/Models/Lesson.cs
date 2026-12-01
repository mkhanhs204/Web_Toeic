using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FluentStep.DAL.Models
{
    public class Lesson
    {
        public int Id { get; set; }
        public int Level_Id { get; set; }
        public string Title { get; set; }
        public int Sort_Order { get; set; }

        // Navigation
        public Level Level { get; set; }
        public ICollection<UserProgress> UserProgresses { get; set; }
        public ICollection<Section> Sections { get; set; }

        public virtual ICollection<Test> Tests { get; set; } = new List<Test>();
    }

}
