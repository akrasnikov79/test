using MediatR;
using Template.Domain.Common.Interfaces;
using Template.Domain.Dto;
using Template.Domain.Entities;
using Template.Domain.Interfaces.Persistence;

namespace Template.Application.Features.Users.Commands;

public record UpdateUserCommand(int Id, UpdateUserRequest Request) : IRequest<UserDto?>;

public class UpdateUserCommandHandler : IRequestHandler<UpdateUserCommand, UserDto?>
{
    private readonly IPostgresRepository<User> _userRepository;
    private readonly IPostgresRepository<Role> _roleRepository;
    private readonly IPostgresRepository<Organization> _organizationRepository;

    public UpdateUserCommandHandler(
        IPostgresRepository<User> userRepository,
        IPostgresRepository<Role> roleRepository,
        IPostgresRepository<Organization> organizationRepository)
    {
        _userRepository = userRepository;
        _roleRepository = roleRepository;
        _organizationRepository = organizationRepository;
    }

    public async Task<UserDto?> Handle(UpdateUserCommand command, CancellationToken cancellationToken)
    {
        var request = command.Request;
        var user = await _userRepository.GetByIdAsync(command.Id, cancellationToken);
        
        if (user == null)
            return null;

        user.Login = request.Login;
        user.Name = request.Name;
        user.UpdateAt = DateTimeOffset.UtcNow;

        // Update roles
        if (request.RoleIds.Any())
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
        else
        {
            user.Roles = new List<Role>();
        }

        // Update organizations
        if (request.OrganizationIds.Any())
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
        else
        {
            user.Organizations = new List<Organization>();
        }

        await _userRepository.UpdateAsync(user, cancellationToken);
        var updatedUser = user;

        return new UserDto
        {
            Id = updatedUser.Id,
            Login = updatedUser.Login,
            Name = updatedUser.Name,
            LastLogin = updatedUser.LastLogin,
            RoleIds = updatedUser.Roles?.Select(r => r.Id).ToList() ?? new List<int>(),
            OrganizationIds = updatedUser.Organizations?.Select(o => o.Id).ToList() ?? new List<int>(),
            CreateAt = updatedUser.CreateAt,
            UpdateAt = updatedUser.UpdateAt
        };
    }
}
