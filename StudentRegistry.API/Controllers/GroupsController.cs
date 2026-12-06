using Microsoft.AspNetCore.Mvc;
using StudentRegistry.Domain.Contracts;

namespace StudentRegistry.API.Controllers;

[ApiController]
[Route("api/groups")]
public sealed class GroupsController(ICatalogRepository<StudyGroupInput, StudyGroupView> repository) : ControllerBase
{
    [HttpGet]
    public Task<IReadOnlyList<StudyGroupView>> List([FromQuery] string? q, CancellationToken token) =>
        repository.ListAsync(q, token);

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<StudyGroupView>> Get(Guid id, CancellationToken token)
    {
        var item = await repository.FindAsync(id, token);
        return item is null ? NotFound() : Ok(item);
    }

    [HttpPost]
    public async Task<IActionResult> Create(StudyGroupInput input, CancellationToken token)
    {
        var id = await repository.CreateAsync(input, token);
        return CreatedAtAction(nameof(Get), new { id }, new { id });
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, StudyGroupInput input, CancellationToken token) =>
        await repository.UpdateAsync(id, input, token) ? NoContent() : NotFound();

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken token) =>
        await repository.DeleteAsync(id, token) ? NoContent() : NotFound();
}
