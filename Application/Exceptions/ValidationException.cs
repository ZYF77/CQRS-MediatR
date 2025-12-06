using System;
using FluentValidation.Results;

namespace Application.Exceptions;
/// <summary>
/// 自定义异常类,用于封装验证失败的信息
/// </summary>
public class ValidationException(IEnumerable<ValidationFailure> failures) : Exception("One or more validation failures have occurred.")
{
    public List<string> Errors { get; } = [.. failures.GroupBy(e => e.PropertyName).Select(g => $"{g.Key}:{string.Join(", ", g.Select(x => x.ErrorMessage))}")];
}
