using System.Reflection;
using Application.Behaviors;
using FluentValidation;
using MediatR;
using Microsoft.Extensions.DependencyInjection;

namespace Application;

public static class DependencyInjection
{
    /// <summary>
    /// 注册应用层服务，唯一对外窗口
    /// </summary>
    /// <param name="services">依赖注入</param>
    /// <returns></returns>
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddMediatR(cfg =>
        {
            cfg.RegisterServicesFromAssembly(Assembly.GetExecutingAssembly());
            cfg.AddBehavior(typeof(IPipelineBehavior<,>),typeof(ValidationBehavior<,>));
        }); 

        //AddValidatorsFromAssembly 会扫描程序集，注册所有继承 AbstractValidator<T> 的类。
        services.AddValidatorsFromAssembly(Assembly.GetExecutingAssembly()); 

        // services.AddAutoMapper(Assembly.GetExecutingAssembly());
        return services;

    }
}
