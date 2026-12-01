using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;

namespace FluentStep.DAL.Models
{
    public class Course
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public string Thumbnail { get; set; }

        public DateTime Created_At { get; set; } = DateTime.Now;

        // Navigation
        public ICollection<Level> Levels { get; set; }
    }
}
