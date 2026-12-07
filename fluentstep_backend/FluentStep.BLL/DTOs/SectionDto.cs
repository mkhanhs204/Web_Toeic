using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FluentStep.BLL.DTOs
{
    public class SectionDto
    {
        public int Lesson_Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Video_Url { get; set; } = string.Empty;
        public string? Document_Url { get; set; }
        public string Theory_Content { get; set; } = string.Empty;
        public int Sort_Order { get; set; }
        public int Duration { get; set; }
    }

    public class SectionResponseDto
    {
        public int Id { get; set; }
        public int Lesson_Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Video_Url { get; set; } = string.Empty;
        public string? Document_Url { get; set; }
        public string Theory_Content { get; set; } = string.Empty;
        public int Sort_Order { get; set; }
        public int Duration { get; set; }
    }

}
