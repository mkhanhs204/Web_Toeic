using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FluentStep.BLL.DTOs
{
    public class DashboardStatsDto
    {
        public int TotalCourses { get; set; }
        public int TotalLessons { get; set; }
        public int TotalUsers { get; set; } 
        public int TotalTest { get; set; }
    }
}
