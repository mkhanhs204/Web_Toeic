using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FluentStep.BLL.DTOs
{
    public class LevelUpdateDto
    {
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public int Difficulty { get; set; }
        public int TargetScore { get; set; }
        public int Price { get; set; }
        public int Sort_Order { get; set; }

        public bool Is_Active { get; set; }

    }

    public class LevelCreateDto : LevelUpdateDto
    {
        public int Course_Id { get; set; }
    }
}
