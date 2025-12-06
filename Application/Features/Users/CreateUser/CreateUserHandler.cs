using System;
using Domain.Entities;
using Domain.Interfaces;
using MediatR;

namespace Application.Features.Users.CreateUser;
/// <summary>
/// Handler 只负责协调：调用领域模型 + 调用仓储。
/// </summary>
/// <param name="userRepository"></param>
public class CreateUserHandler(IUserRepository userRepository) : IRequestHandler<CreateUserCommand, Guid>
{
    public async Task<Guid> Handle(CreateUserCommand request, CancellationToken cancellationToken)
    {
        // 调用领域模型Domain进行业务合理性验证
        var user = new User(request.Name, request.Email);
        await userRepository.AddAsync(user);
        return user.Id;
    }
}
