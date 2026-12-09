using FluentStep.BLL.DTOs;
using FluentValidation;

namespace FluentStep.BLL.Validators;

public class UserCreateDtoValidator : AbstractValidator<UserCreateDto>
{
    public UserCreateDtoValidator()
    {
        RuleFor(x => x.Full_Name)
            .NotEmpty().WithMessage("Họ tên không được để trống.")
            .MaximumLength(150).WithMessage("Họ tên tối đa 150 ký tự.");

        RuleFor(x => x.Email)
            .NotEmpty().WithMessage("Email không được để trống.")
            .EmailAddress().WithMessage("Email không đúng định dạng.")
            .MaximumLength(256).WithMessage("Email tối đa 256 ký tự.");

        RuleFor(x => x.Password_Hash)
            .NotEmpty().WithMessage("Mật khẩu không được để trống.")
            .MinimumLength(6).WithMessage("Mật khẩu phải có ít nhất 6 ký tự.")
            .MaximumLength(64).WithMessage("Mật khẩu tối đa 64 ký tự.");
    }
}

public class UserUpdateValidator : AbstractValidator<UserUpdate>
{
    public UserUpdateValidator()
    {
        RuleFor(x => x.Full_Name)
            .NotEmpty().WithMessage("Họ tên không được để trống.")
            .MaximumLength(150).WithMessage("Họ tên tối đa 150 ký tự.");

        RuleFor(x => x.Email)
            .NotEmpty().WithMessage("Email không được để trống.")
            .EmailAddress().WithMessage("Email không đúng định dạng.")
            .MaximumLength(256).WithMessage("Email tối đa 256 ký tự.");

        When(x => !string.IsNullOrWhiteSpace(x.Password_Hash), () =>
        {
            RuleFor(x => x.Password_Hash!)
                .MinimumLength(6).WithMessage("Mật khẩu phải có ít nhất 6 ký tự.")
                .MaximumLength(64).WithMessage("Mật khẩu tối đa 64 ký tự.");
        });
    }
}

public class CourseDTOsValidator : AbstractValidator<CourseDTOs>
{
    public CourseDTOsValidator()
    {
        RuleFor(x => x.Title)
            .NotEmpty().WithMessage("Tên khóa học không được để trống.")
            .MaximumLength(200).WithMessage("Tên khóa học tối đa 200 ký tự.");
    }
}

public class LevelCreateDtoValidator : AbstractValidator<LevelCreateDto>
{
    public LevelCreateDtoValidator()
    {
        RuleFor(x => x.Course_Id)
            .GreaterThan(0).WithMessage("Course_Id phải lớn hơn 0.");

        RuleFor(x => x.Title)
            .NotEmpty().WithMessage("Tên level không được để trống.")
            .MaximumLength(200).WithMessage("Tên level tối đa 200 ký tự.");
    }
}

public class LevelUpdateDtoValidator : AbstractValidator<LevelUpdateDto>
{
    public LevelUpdateDtoValidator()
    {
        RuleFor(x => x.Title)
            .NotEmpty().WithMessage("Tên level không được để trống.")
            .MaximumLength(200).WithMessage("Tên level tối đa 200 ký tự.");

        RuleFor(x => x.Sort_Order)
            .GreaterThan(0).WithMessage("Sort_Order phải lớn hơn 0.");
    }
}

public class LessonDtosValidator : AbstractValidator<LessonDtos>
{
    public LessonDtosValidator()
    {
        RuleFor(x => x.Level_Id)
            .GreaterThan(0).WithMessage("Level_Id phải lớn hơn 0.");

        RuleFor(x => x.Title)
            .NotEmpty().WithMessage("Tên bài học không được để trống.")
            .MaximumLength(200).WithMessage("Tên bài học tối đa 200 ký tự.");
    }
}

public class SectionDtoValidator : AbstractValidator<SectionDto>
{
    public SectionDtoValidator()
    {
        RuleFor(x => x.Lesson_Id)
            .GreaterThan(0).WithMessage("Lesson_Id phải lớn hơn 0.");

        RuleFor(x => x.Title)
            .NotEmpty().WithMessage("Tên section không được để trống.")
            .MaximumLength(200).WithMessage("Tên section tối đa 200 ký tự.");

        RuleFor(x => x.Sort_Order)
            .GreaterThanOrEqualTo(0).WithMessage("Sort_Order không hợp lệ.");
    }
}

public class CreateLessonBundleDtoValidator : AbstractValidator<CreateLessonBundleDto>
{
    public CreateLessonBundleDtoValidator()
    {
        RuleFor(x => x.Level_Id)
            .GreaterThan(0).WithMessage("Level_Id phải lớn hơn 0.");

        RuleFor(x => x.Title)
            .NotEmpty().WithMessage("Tên bài học không được để trống.")
            .MaximumLength(200).WithMessage("Tên bài học tối đa 200 ký tự.");
    }
}

public class TestUploadDtoValidator : AbstractValidator<TestUploadDto>
{
    public TestUploadDtoValidator()
    {
        RuleFor(x => x.Title)
            .NotEmpty().WithMessage("Tên bài test không được để trống.")
            .MaximumLength(250).WithMessage("Tên bài test tối đa 250 ký tự.");

        RuleFor(x => x.TimeLimit)
            .GreaterThan(0).WithMessage("TimeLimit phải lớn hơn 0 phút.");

        RuleFor(x => x.Questions)
            .NotEmpty().WithMessage("Bài test phải có ít nhất 1 câu hỏi.");
    }
}

public class ToeicTestUpsertDtoValidator : AbstractValidator<ToeicTestUpsertDto>
{
    public ToeicTestUpsertDtoValidator()
    {
        RuleFor(x => x.Title)
            .NotEmpty().WithMessage("Tên bài test không được để trống.")
            .MaximumLength(250).WithMessage("Tên bài test tối đa 250 ký tự.");

        RuleFor(x => x.TimeLimitMinutes)
            .GreaterThan(0).WithMessage("Thời gian làm bài phải lớn hơn 0 phút.");

        RuleFor(x => x.QuestionGroups)
            .NotEmpty().WithMessage("Bài test TOEIC phải có ít nhất 1 nhóm câu hỏi (Part).");

        RuleForEach(x => x.QuestionGroups).ChildRules(group =>
        {
            group.RuleFor(g => (int)g.PartNumber)
                .InclusiveBetween(1, 7).WithMessage("PartNumber của đề TOEIC phải từ 1 đến 7.");

            group.RuleFor(g => g.Questions)
                .NotEmpty().WithMessage("Mỗi nhóm Part phải có ít nhất 1 câu hỏi.");

            group.RuleForEach(g => g.Questions).ChildRules(q =>
            {
                q.RuleFor(item => item)
                    .Must(item =>
                    {
                        if (string.Equals(item.QuestionType, "FillInBlank", StringComparison.OrdinalIgnoreCase))
                        {
                            return item.Answers != null &&
                                   item.Answers.Any(ans => ans.IsCorrect && !string.IsNullOrWhiteSpace(ans.AnswerText));
                        }

                        return item.Answers != null &&
                               item.Answers.Count >= 2 &&
                               item.Answers.Any(ans => ans.IsCorrect);
                    })
                    .WithMessage("Câu hỏi trắc nghiệm phải có ít nhất 2 đáp án và 1 đáp án đúng; câu điền từ phải có ít nhất 1 đáp án đúng.");
            });
        });
    }
}

public class ProgressUpdateDtoValidator : AbstractValidator<ProgressUpdateDto>
{
    public ProgressUpdateDtoValidator()
    {
        RuleFor(x => x.UserId).GreaterThan(0).WithMessage("UserId không hợp lệ.");
        RuleFor(x => x.LessonId).GreaterThan(0).WithMessage("LessonId không hợp lệ.");
        RuleFor(x => x.SectionId).GreaterThan(0).WithMessage("SectionId không hợp lệ.");
    }
}

public class TestResultDTOValidator : AbstractValidator<TestResultDTO>
{
    public TestResultDTOValidator()
    {
        RuleFor(x => x.UserId).GreaterThan(0).WithMessage("UserId không hợp lệ.");
        RuleFor(x => x.TestId).GreaterThan(0).WithMessage("TestId không hợp lệ.");
    }
}

public class UpdateProfileDtoValidator : AbstractValidator<UpdateProfileDto>
{
    public UpdateProfileDtoValidator()
    {
        RuleFor(x => x.Full_Name)
            .NotEmpty().WithMessage("Họ tên không được để trống.")
            .MaximumLength(150).WithMessage("Họ tên tối đa 150 ký tự.");

        When(x => !string.IsNullOrWhiteSpace(x.AvatarUrl), () =>
        {
            RuleFor(x => x.AvatarUrl!)
                .MaximumLength(500).WithMessage("Đường dẫn ảnh đại diện tối đa 500 ký tự.");
        });

        When(x => x.TargetScore.HasValue, () =>
        {
            RuleFor(x => x.TargetScore!.Value)
                .InclusiveBetween(10, 990).WithMessage("Mục tiêu điểm TOEIC phải nằm trong khoảng 10 đến 990.");
        });
    }
}

public class ChangePasswordDtoValidator : AbstractValidator<ChangePasswordDto>
{
    public ChangePasswordDtoValidator()
    {
        RuleFor(x => x.NewPassword)
            .NotEmpty().WithMessage("Mật khẩu mới không được để trống.")
            .MinimumLength(6).WithMessage("Mật khẩu mới phải có ít nhất 6 ký tự.")
            .MaximumLength(64).WithMessage("Mật khẩu mới tối đa 64 ký tự.");

        RuleFor(x => x.ConfirmPassword)
            .Equal(x => x.NewPassword).WithMessage("Mật khẩu xác nhận không khớp.");
    }
}
