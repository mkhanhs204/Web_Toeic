using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FluentStep.BLL.DTOs
{
    public class TestResultDTO
    {
        public int UserId { get; set; }
        public int TestId { get; set; }
        public float Score { get; set; }
        public DateTime SubmittedAt { get; set; }
        public List<AnswerDTO> Answers { get; set; }
    }

    public class AnswerDTO
    {
        public int QuestionId { get; set; }
        public int AnswerId { get; set; }
    }
}
