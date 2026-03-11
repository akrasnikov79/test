using MediatR;
using Microsoft.AspNetCore.Mvc;
using Template.Application.Features.Users.Commands;
using Template.Application.Features.Users.Queries;
using Template.Domain.Dto;

namespace Template.Web.Controllers.V1;

[ApiController]
[Route("api/v1/[controller]")]
[Produces("application/json")]
public class UsersController : ControllerBase
{
    private readonly IMediator _mediator;
  
    public UsersController(IMediator mediator)
    {
        _mediator = mediator??throw new ArgumentNullException(nameof(mediator));
    }

    /// <summary>
    /// Получить всех пользователей
    /// </summary>
    /// <param name="cancellationToken">Токен отмены</param>
    /// <returns>Список всех пользователей</returns>
    [HttpGet]
    public async Task<ActionResult<List<UserDto>>> GetAllUsers(CancellationToken cancellationToken)
    {
        var users = await _mediator.Send(new GetAllUsersQuery(), cancellationToken);
        return Ok(users);
    }

    /// <summary>
    /// Получить пользователя по ID
    /// </summary>
    /// <param name="id">ID пользователя</param>
    /// <param name="cancellationToken">Токен отмены</param>
    /// <returns>Пользователь с указанным ID</returns>
    [HttpGet("{id}")]
    public async Task<ActionResult<UserDto>> GetUserById(int id, CancellationToken cancellationToken)
    {
        var user = await _mediator.Send(new GetUserByIdQuery(id), cancellationToken);
        
        if (user == null)
            return NotFound($"Пользователь с ID {id} не найден");

        return Ok(user);
    }

    /// <summary>
    /// Создать нового пользователя
    /// </summary>
    /// <param name="request">Данные для создания пользователя</param>
    /// <param name="cancellationToken">Токен отмены</param>
    /// <returns>Созданный пользователь</returns>
    [HttpPost]
    public async Task<ActionResult<UserDto>> CreateUser([FromBody] CreateUserRequest request, CancellationToken cancellationToken)
    { 

        var user = await _mediator.Send(new CreateUserCommand(request), cancellationToken);
        return CreatedAtAction(nameof(GetUserById), new { id = user.Id }, user);
    }

    /// <summary>
    /// Обновить существующего пользователя
    /// </summary>
    /// <param name="id">ID пользователя</param>
    /// <param name="request">Данные для обновления пользователя</param>
    /// <param name="cancellationToken">Токен отмены</param>
    /// <returns>Обновленный пользователь</returns>
    [HttpPut("{id}")]
    public async Task<ActionResult<UserDto>> UpdateUser(int id, [FromBody] UpdateUserRequest request, CancellationToken cancellationToken)
    { 

        var user = await _mediator.Send(new UpdateUserCommand(id, request), cancellationToken);
        
        if (user == null)
            return NotFound($"Пользователь с ID {id} не найден");

        return Ok(user);
    }

    /// <summary>
    /// Удалить пользователя
    /// </summary>
    /// <param name="id">ID пользователя</param>
    /// <param name="cancellationToken">Токен отмены</param>
    /// <returns>Результат операции удаления</returns>
    [HttpDelete("{id}")]
    public async Task<ActionResult> DeleteUser(int id, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new DeleteUserCommand(id), cancellationToken);
        
        if (!result)
            return NotFound($"Пользователь с ID {id} не найден");

        return NoContent();
    }
}
