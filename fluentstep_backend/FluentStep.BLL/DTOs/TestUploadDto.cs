using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FluentStep.BLL.DTOs
{
    public class TestUploadDto
    {
        public string Title { get; set; }
        public int Duration { get; set; }
        public string Description { get; set; }
        public List<QuestionDto> Questions { get; set; }
        public int? Lesson_Id { get; set; }
        public int Level_Id { get; set; }
        public int TimeLimit { get; set; }

    }

    public class QuestionDto
    {
        public int Id { get; set; }
        public string QuestionText { get; set; }
        public List<AnswerDto> Answers { get; set; }
    }

    public class AnswerDto
    {
        public int Id { get; set; }
        public string AnswerText { get; set; }
        public bool IsCorrect { get; set; }
    }


}
