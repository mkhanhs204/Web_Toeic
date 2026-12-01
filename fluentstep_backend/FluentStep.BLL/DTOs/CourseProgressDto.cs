using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FluentStep.BLL.DTOs
{
    public class CourseProgressDto
    {
        public int CourseId { get; set; }
        public double ProgressPercent { get; set; }
        public List<UserProgress> Details { get; set; }
    }
}
