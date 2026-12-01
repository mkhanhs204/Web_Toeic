using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FluentStep.BLL.DTOs
{
    public class CreateLessonBundleDto
    {
        public int Level_Id { get; set; }
        public string Title { get; set; } = string.Empty;
       

        public List<CreateSectionDto> Sections { get; set; } = new();
    }

    public class CreateSectionDto
    {
        public string Title { get; set; } = string.Empty;
        public string Video_Url { get; set; } = string.Empty;
        public string Theory_Content { get; set; } = string.Empty;
        public int Duration { get; set; }
       
    }

}
