using System;
using Domain.Interfaces;
using FluentValidation;
using FluentValidation.Validators;

namespace Application.Features.Users.CreateUser;

public class UniqueEmailValidator(IUserRepository userRepository) : AsyncPropertyValidator<CreateUserCommand, string> //<容器类型, 属性类型>,Email是string类型
{
    /// <summary>
    /// 用于生成默认错误消息占位符
    /// </summary>
    public override string Name => "UniqueEmailValidator";

    /// <summary>
    /// 异步验证方法
    /// </summary>
    /// <param name="context"></param>
    /// <param name="value"></param>
    /// <param name="cancellation"></param>
    /// <returns></returns>
    /// <exception cref="NotImplementedException"></exception>
    public override Task<bool> IsValidAsync(ValidationContext<CreateUserCommand> context, string email, CancellationToken cancellation)
    {
        // var exists = await userRepository.ExistsByEmailAsync(email);
        // return !exists; //如果存在,则验证失败
        throw new NotImplementedException();
    }
}
