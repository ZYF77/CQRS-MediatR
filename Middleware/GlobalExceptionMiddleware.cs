using System;
using FluentValidation;

namespace WebApplication1.Middleware;
/// <summary>
/// 全局异常处理中间件,捕获未处理的异常并进行统一处理,如记录日志、返回标准化错误响应等。把异常翻译成HTTP响应。
/// </summary>
/// <param name="next"></param>
/// <param name="logger"></param>
public class GlobalExceptionMiddleware(RequestDelegate next, ILogger<GlobalExceptionMiddleware> logger)
{
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await next(context);
        }
        catch (ValidationException ex) //捕获Validator验证异常(用户输入)
        {
            logger.LogWarning(ex, "Validation error failed.");
            await HandleValidationExceptionAsync(context, ex);
        }
        catch (Exception ex) //捕获其他未处理异常(系统)
        {
            logger.LogError(ex, "Unexpected error occurred.");
            await HandleUnexpectedExceptionAsync(context);
        }
    }
    public static Task HandleValidationExceptionAsync(HttpContext context, ValidationException ex)
    {
        context.Response.StatusCode = StatusCodes.Status400BadRequest;
        context.Response.ContentType = "application/json";
        var errors = ex.Errors
            .GroupBy(e => e.PropertyName)
            .ToDictionary(
                g => g.Key,
                g => g.Select(e => e.ErrorMessage).ToArray()
            );
        var response = new
        {
            Title = "One or more validation errors occurred.",
            Error = errors,
        };
        return context.Response.WriteAsJsonAsync(response);
    }

    public static Task HandleUnexpectedExceptionAsync(HttpContext context)
    {
        context.Response.StatusCode = StatusCodes.Status500InternalServerError;
        context.Response.ContentType = "application/json";
        return context.Response.WriteAsync("{\"title\":\"An error occurred.\"}"); //生产环境不暴露详细错误信息
    }
}
