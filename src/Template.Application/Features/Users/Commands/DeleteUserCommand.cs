using MediatR;
using Template.Domain.Common.Interfaces;
using Template.Domain.Entities;
using Template.Domain.Interfaces.Persistence;

namespace Template.Application.Features.Users.Commands;

public record DeleteUserCommand(int Id) : IRequest<bool>;

public class DeleteUserCommandHandler : IRequestHandler<DeleteUserCommand, bool>
{
    private readonly IPostgresRepository<User> _userRepository;

    public DeleteUserCommandHandler(IPostgresRepository<User> userRepository)
    {
        _userRepository = userRepository;
    }

    public async Task<bool> Handle(DeleteUserCommand request, CancellationToken cancellationToken)
    {
        var user = await _userRepository.GetByIdAsync(request.Id, cancellationToken);
        
        if (user == null)
            return false;

        await _userRepository.DeleteAsync(user, cancellationToken);
        return true;
    }
}
