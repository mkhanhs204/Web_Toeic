using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FluentStep.BLL.DTOs;

namespace FluentStep.BLL.IService
{
    public interface ILessonBundleService
    {
        Task<int> CreateLessonBundleAsync(CreateLessonBundleDto dto);
    }

}
