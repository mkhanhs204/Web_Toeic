using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FluentStep.DAL.Models;

namespace FluentStep.BLL.DTOs
{
    public class LessonDtos
    {
        public int Level_Id { get; set; }
        public string Title { get; set; }
        public int Sort_Order { get; set; }

    }
}