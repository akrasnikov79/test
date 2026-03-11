using MediatR;
using Template.Domain.Dto;
using Template.Domain.Entities;
using Template.Domain.Interfaces.Persistence;

namespace Template.Application.Features.Users.Commands;

public record CreateUserCommand(CreateUserRequest Request) : IRequest<UserDto>;

public class CreateUserCommandHandler : IRequestHandler<CreateUserCommand, UserDto>
{
    private readonly IPostgresRepository<User> _userRepository;
    private readonly IPostgresRepository<Role> _roleRepository;
    private readonly IPostgresRepository<Organization> _organizationRepository;

    public CreateUserCommandHandler(
        IPostgresRepository<User> userRepository,
        IPostgresRepository<Role> roleRepository,
        IPostgresRepository<Organization> organizationRepository)
    {
        _userRepository = userRepository;
        _roleRepository = roleRepository;
        _organizationRepository = organizationRepository;
    }

    public async Task<UserDto> Handle(CreateUserCommand command, CancellationToken cancellationToken)
    {
        var request = command.Request;
        
        var user = new User
        {
            Login = request.Login,
            Name = request.Name,
            CreateAt = DateTimeOffset.UtcNow,
            UpdateAt = DateTimeOffset.UtcNow,
            Roles = new List<Role>(),
            Organizations = new List<Organization>()
        };

        // Load roles if provided
        if (request.RoleIds.Count != 0)
        {
            var roles = new List<Role>();
            foreach (var roleId in request.RoleIds)
            {
                var role = await _roleRepository.GetByIdAsync(roleId, cancellationToken);
                if (role != null)
                    roles.Add(role);
            }
            user.Roles = roles;
        }

        // Load organizations if provided
        if (request.OrganizationIds.Count != 0)
        {
            var organizations = new List<Organization>();
            foreach (var orgId in request.OrganizationIds)
            {
                var organization = await _organizationRepository.GetByIdAsync(orgId, cancellationToken);
                if (organization != null)
                    organizations.Add(organization);
            }
            user.Organizations = organizations;
        }

        var createdUser = await _userRepository.AddAsync(user, cancellationToken);

        return new UserDto
        {
            Id = createdUser.Id,
            Login = createdUser.Login,
            Name = createdUser.Name,
            LastLogin = createdUser.LastLogin,
            RoleIds = createdUser.Roles?.Select(r => r.Id).ToList() ?? new List<int>(),
            OrganizationIds = createdUser.Organizations?.Select(o => o.Id).ToList() ?? new List<int>(),
            CreateAt = createdUser.CreateAt,
            UpdateAt = createdUser.UpdateAt
        };
    }
}
