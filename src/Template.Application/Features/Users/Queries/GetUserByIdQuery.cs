using MediatR;
using Template.Domain.Common.Interfaces;
using Template.Domain.Dto;
using Template.Domain.Entities;
using Template.Domain.Interfaces.Persistence;

namespace Template.Application.Features.Users.Queries;

public record GetUserByIdQuery(int Id) : IRequest<UserDto?>, ICacheable
{
    public string GetEntityName()
    {
        return typeof(User).Name;
    }
}

public class GetUserByIdQueryHandler : IRequestHandler<GetUserByIdQuery, UserDto?>
{
    private readonly IPostgresRepository<User> _userRepository;

    public GetUserByIdQueryHandler(IPostgresRepository<User> userRepository)
    {
        _userRepository = userRepository ?? throw new ArgumentNullException(nameof(userRepository));
    }

    public async Task<UserDto?> Handle(GetUserByIdQuery request, CancellationToken cancellationToken)
    {
        var user = await _userRepository.GetByIdAsync(request.Id, cancellationToken);

        if (user == null)
            return null;

        return MapToDto(user);
    }

    private static UserDto MapToDto(User user)
    {
        return new UserDto
        {
            Id = user.Id,
            Login = user.Login,
            Name = user.Name,
            LastLogin = user.LastLogin,
            RoleIds = user.Roles?.Select(r => r.Id).ToList() ?? new List<int>(),
            OrganizationIds = user.Organizations?.Select(o => o.Id).ToList() ?? new List<int>(),
            CreateAt = user.CreateAt,
            UpdateAt = user.UpdateAt
        };
    }
}
