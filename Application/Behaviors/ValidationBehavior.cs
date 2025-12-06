using FluentValidation;
using MediatR;

namespace Application.Behaviors;
/// <summary>
/// 实现自动验证,在 Handler 执行前后插入逻辑
/// </summary>
public class ValidationBehavior<TRequest, TResponse>(IEnumerable<IValidator<TRequest>> validators) 
    : IPipelineBehavior<TRequest, TResponse> where TRequest : IRequest<TResponse> //泛型约束,保证了这个管道行为只服务于 MediatR 的请求;实现IPipelineBehavior接口，插队到 Handler 执行之前
{
    public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
    {
        if(validators.Any())
        {
            //执行所有验证器
            var context = new ValidationContext<TRequest>(request);
            var validationResults = await Task.WhenAll(
                validators.Select(v => v.ValidateAsync(context, cancellationToken)));
            var failures = validationResults
                .SelectMany(result => result.Errors)
                .Where(failure => failure != null)
                .ToList();

            if (failures.Any())
            {
                throw new ValidationException(failures);
            }
            return await next();
        }
        return await next();
    }
}
