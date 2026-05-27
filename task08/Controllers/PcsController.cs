using Microsoft.AspNetCore.Mvc;
using task08.DTOs.Requests;
using task08.Services;

namespace task08.Controllers;

[ApiController]
[Route("api/pcs")]
public class PcsController : ControllerBase
{
    private readonly IPcService _pcService;

    public PcsController(IPcService pcService)
    {
        _pcService = pcService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var pcs = await _pcService.GetAllAsync();
        return Ok(pcs);
    }

    [HttpGet("{id}/components")]
    public async Task<IActionResult> GetWithComponents(int id)
    {
        var pc = await _pcService.GetWithComponentsAsync(id);
        if (pc == null) return NotFound();
        return Ok(pc);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreatePcDto dto)
    {
        var created = await _pcService.CreateAsync(dto);
        return CreatedAtAction(nameof(GetWithComponents), new { id = created.Id }, created);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdatePcDto dto)
    {
        var updated = await _pcService.UpdateAsync(id, dto);
        if (updated == null) return NotFound();
        return Ok(updated);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var deleted = await _pcService.DeleteAsync(id);
        if (!deleted) return NotFound();
        return NoContent();
    }
}
