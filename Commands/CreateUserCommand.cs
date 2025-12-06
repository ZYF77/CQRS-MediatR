using MediatR;

namespace WebApplication1.Commands
{
    public record CreateUserCommand(string Name,string Email): IRequest<Guid>; //有返回值的命令
}
