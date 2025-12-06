using MediatR;
using WebApplication1.Commands;

namespace WebApplication1.Handlers
{
    public class CreateUserHandler : IRequestHandler<CreateUserCommand, Guid>
    {
        public Task<Guid> Handle(CreateUserCommand request, CancellationToken cancellationToken)
        {
            Console.WriteLine($"Creating User: {request.Name}({request.Email})");
            return Task.FromResult(Guid.NewGuid());
        }
    }
}
