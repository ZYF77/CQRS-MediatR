using MediatR;
using WebApplication1.Queries;

namespace WebApplication1.Handlers;

public class GetUsersHandler : IRequestHandler<GetUserQuery, List<UserDto>>
{
    public Task<List<UserDto>> Handle(GetUserQuery request, CancellationToken cancellationToken)
    {
        var users = new List<UserDto>
        {
            new(Guid.NewGuid(),"Alice","alice@example.com"),
            new(Guid.NewGuid(),"Jack","jack@example.com")
        };
        return Task.FromResult(users);
    }
}