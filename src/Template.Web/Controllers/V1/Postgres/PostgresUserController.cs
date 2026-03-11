using Microsoft.AspNetCore.Mvc;
using Template.Domain.Entities;
using Template.Domain.Interfaces.Persistence;

namespace Template.Web.Controllers.V1.Postgres;

/// <summary>
/// CRUD контроллер для управления мобильными пользователями Postgres
/// </summary>
[ApiController]
[Route("api/v1/postgres/[controller]")]
public class PostgresUserController : BaseController
{
    private readonly IPostgresRepository<User> _repository;
    private readonly ILogger<PostgresUserController> _logger;

    public PostgresUserController(
        IPostgresRepository<User> repository,
        ILogger<PostgresUserController> logger)
    {
        _repository = repository ?? throw new ArgumentNullException(nameof(repository));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }
   
} 
