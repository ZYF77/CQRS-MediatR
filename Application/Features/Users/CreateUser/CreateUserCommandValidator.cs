using Domain.Interfaces;
using FluentValidation;

namespace Application.Features.Users.CreateUser;
/// <summary>
/// Validator 只负责验证输入数据格式.业务合理性的验证应在Domain领域层中完成。
/// </summary>
public class CreateUserCommandValidator : AbstractValidator<CreateUserCommand>
{
    public CreateUserCommandValidator(IUserRepository userRepository)
    {
        RuleFor(x => x.Name) //PropertyName
            .NotEmpty().WithMessage("Name is required.")
            .MaximumLength(100).WithMessage("Name cannot exceed 100 characters.");
        RuleFor(x => x.Email)
            .NotEmpty().WithMessage("Email is required.")
            .EmailAddress().WithMessage("A valid email is required.")
            .SetAsyncValidator(new UniqueEmailValidator(userRepository)).WithMessage("Email have used."); //使用自定义的异步验证器
            
        //条件验证
        When(x => !string.IsNullOrEmpty(x.Email), () =>
        {
            RuleFor(x => x.Email)
                .Must(email => email.EndsWith("@example.com"))
                .WithMessage("Email must be from the domain 'example.com'.");
        });
    }
}
