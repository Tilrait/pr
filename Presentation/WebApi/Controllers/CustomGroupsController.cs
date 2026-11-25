using Application.Behaviour.CustomGroups;
using Application.Features.CustomGroups;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApi.Dtos.CustomGroups;

namespace WebApi.Controllers;

[ApiController]
[Route("api/custom-groups")]
public sealed class CustomGroupsController(ISender sender) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<CustomGroupDto>>> GetAll(
        CancellationToken cancellationToken,
        [FromQuery] string? search = null,
        [FromQuery] int? studyProgramId = null)
    {
        IReadOnlyList<CustomGroupDto> customGroups = await sender.Send(
            new GetCustomGroupsQuery(search, studyProgramId),
            cancellationToken);

        return Ok(customGroups);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<CustomGroupDto>> GetById(
        int id,
        CancellationToken cancellationToken)
    {
        CustomGroupDto customGroup = await sender.Send(
            new GetCustomGroupByIdQuery(id),
            cancellationToken);

        return Ok(customGroup);
    }

    [HttpPost]
    public async Task<ActionResult<CustomGroupDto>> Create(
        [FromBody] CreateCustomGroupDto dto,
        CancellationToken cancellationToken)
    {
        CustomGroupDto customGroup = await sender.Send(
            new CreateCustomGroupCommand(dto.Name, dto.Description, dto.StudyProgramId),
            cancellationToken);

        return CreatedAtAction(
            nameof(GetById),
            new { id = customGroup.Id },
            customGroup);
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<CustomGroupDto>> Update(
        int id,
        [FromBody] UpdateCustomGroupDto dto,
        CancellationToken cancellationToken)
    {
        try
        {
            CustomGroupDto customGroup = await sender.Send(
                new UpdateCustomGroupCommand(id, dto.Name, dto.Description, dto.StudyProgramId),
                cancellationToken);

            return Ok(customGroup);
        }
        catch (DbUpdateException)
        {
            return Conflict("Не удалось обновить группу. Проверьте указанную образовательную программу.");
        }
    }

    [HttpPatch("{id:int}")]
    public async Task<ActionResult<CustomGroupDto>> Patch(
        int id,
        [FromBody] PatchCustomGroupDto dto,
        CancellationToken cancellationToken)
    {
        try
        {
            CustomGroupDto customGroup = await sender.Send(
                new PatchCustomGroupCommand(
                    id,
                    dto.Name,
                    dto.Description,
                    dto.StudyProgramId,
                    dto.HasName,
                    dto.HasDescription,
                    dto.HasStudyProgramId),
                cancellationToken);

            return Ok(customGroup);
        }
        catch (DbUpdateException)
        {
            return Conflict("Не удалось обновить группу. Проверьте указанную образовательную программу.");
        }
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(
        int id,
        CancellationToken cancellationToken)
    {
        bool deleted = await sender.Send(
            new DeleteCustomGroupCommand(id),
            cancellationToken);

        return deleted ? NoContent() : NotFound();
    }
}
