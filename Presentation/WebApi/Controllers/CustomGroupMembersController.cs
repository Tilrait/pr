using Application.Behaviour.CustomGroupMembers;
using Application.Features.CustomGroupMembers;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApi.Dtos.CustomGroupMembers;

namespace WebApi.Controllers;

[ApiController]
[Route("api/custom-group-members")]
public sealed class CustomGroupMembersController(ISender sender) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<CustomGroupMemberDto>>> GetAll(
        CancellationToken cancellationToken,
        [FromQuery] int? customGroupId = null,
        [FromQuery] int? studentId = null,
        [FromQuery] string? studentName = null)
    {
        IReadOnlyList<CustomGroupMemberDto> members = await sender.Send(
            new GetCustomGroupMembersQuery(customGroupId, studentId, studentName),
            cancellationToken);

        return Ok(members);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<CustomGroupMemberDto>> GetById(
        int id,
        CancellationToken cancellationToken)
    {
        CustomGroupMemberDto member = await sender.Send(
            new GetCustomGroupMemberByIdQuery(id),
            cancellationToken);

        return Ok(member);
    }

    [HttpPost]
    public async Task<IActionResult> Create(
        [FromBody] CreateCustomGroupMemberDto dto,
        CancellationToken cancellationToken)
    {
        try
        {
            CustomGroupMemberDto member = await sender.Send(
                new CreateCustomGroupMemberCommand(dto.CustomGroupId, dto.StudentId),
                cancellationToken);

            return CreatedAtAction(nameof(GetById), new { id = member.Id }, member);
        }
        catch (DbUpdateException)
        {
            return Conflict("Не удалось добавить студента в группу. Проверьте указанные ID группы и студента.");
        }
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(
        int id,
        CancellationToken cancellationToken)
    {
        bool deleted = await sender.Send(
            new DeleteCustomGroupMemberCommand(id),
            cancellationToken);

        return deleted ? NoContent() : NotFound();
    }
}
