using MediatR;

namespace WebApplication1.Queries;

public record GetUserQuery : IRequest<List<UserDto>>;

public record UserDto(Guid Id,string Name,string Email);

