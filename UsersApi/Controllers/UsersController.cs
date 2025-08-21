using Microsoft.AspNetCore.Mvc;
using UsersApi.Services;
using UsersApi.Models;
using UsersApi.Dtos;

namespace UsersApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UsersController : ControllerBase
{
    private readonly UsersService _svc;

    public UsersController(UsersService svc) => _svc = svc;

    [HttpGet]
    [ProducesResponseType(typeof(List<User>), StatusCodes.Status200OK)]
    public async Task<ActionResult<List<User>>> Get(
        [FromQuery] string? name,
        [FromQuery] bool? isDeleted,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        [FromQuery] string? sort = "-createdAt")
    {
        var list = await _svc.GetAsync(name, isDeleted, page, pageSize, sort);
        return Ok(list);
    }

    [HttpGet("{id}")]
    [ProducesResponseType(typeof(User), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(string id)
    {
        var user = await _svc.GetByIdAsync(id);
        return user is null ? NotFound() : Ok(user);
    }

    [HttpPost]
    [ProducesResponseType(typeof(User), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Create([FromBody] CreateUserDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.FirstName) || string.IsNullOrWhiteSpace(dto.SecondName))
            return BadRequest("FirstName and SecondName are mandatory to be filled!");

        var user = new User
        {
            FirstName = dto.FirstName.Trim(),
            SecondName = dto.SecondName.Trim(),
            Birthday = dto.Birthday?.Date
        };

        var created = await _svc.CreateAsync(user);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [HttpPut("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(string id, [FromBody] UpdateUserDto dto)
    {
        var ok = await _svc.UpdateAsync(id, u =>
        {
            if (dto.FirstName != null) u.FirstName = dto.FirstName.Trim();
            if (dto.SecondName != null) u.SecondName = dto.SecondName.Trim();
            if (dto.Birthday.HasValue) u.Birthday = dto.Birthday.Value.Date;
            if (dto.IsDeleted.HasValue) u.IsDeleted = dto.IsDeleted.Value;
        });

        return ok ? NoContent() : NotFound();
    }

    [HttpDelete("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(string id, [FromQuery] bool hard = false)
    {
        var ok = hard ? await _svc.HardDeleteAsync(id) : await _svc.SoftDeleteAsync(id);
        return ok ? NoContent() : NotFound();
    }
}
