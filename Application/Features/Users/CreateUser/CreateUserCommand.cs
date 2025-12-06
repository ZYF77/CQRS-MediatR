using System;
using MediatR;

namespace Application.Features.Users.CreateUser;

public record CreateUserCommand(string Name,string Email) : IRequest<Guid>;
