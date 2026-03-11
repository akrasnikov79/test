using MediatR;
using Template.Domain.Common.Interfaces;
using Template.Domain.Dto;
using Template.Domain.Entities;
using Template.Domain.Interfaces.Persistence;

namespace Template.Application.Features.Users.Queries;

public record GetAllUsersQuery : IRequest<List<UserDto>>, ICacheable
{
    public string GetEntityName()
    {
        return typeof(User).Name;
    }
}

public class GetAllUsersQueryHandler : IRequestHandler<GetAllUsersQuery, List<UserDto>>
{
    private readonly IPostgresRepository<User> _userRepository;

    public GetAllUsersQueryHandler(IPostgresRepository<User> userRepository)
    {
        _userRepository = userRepository ?? throw new ArgumentNullException(nameof(userRepository));
    }

    public async Task<List<UserDto>> Handle(GetAllUsersQuery request, CancellationToken cancellationToken)
    {
        var users = await _userRepository.ListAsync(cancellationToken);
        
        return users.Select(MapToDto).ToList();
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
