using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RestorantBackend.Models;
using IdentityTest.Data;
using Microsoft.AspNetCore.Authorization;
using RestorantBackend.DTOs;


[Authorize(Roles = "Admin")]
[Route("api/[controller]")]
[ApiController]
public class TablesController : ControllerBase
{
    private readonly RestorantDbContext _context;
    public TablesController(RestorantDbContext context)
    {
        _context = context;
    }

    // POST: api/Table
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPost]
    public async Task<ActionResult<TableDTOs.Get>> PostTable(TableDTOs.Post table)
    {
        if (!_context.Sectors.Any(s => s.Id == table.SectorId))
        {
            return BadRequest($"Sector with id {table.SectorId} not found");
        }
        if (_context.Tables.Any(t => t.Number == table.Number))
        {
            return BadRequest($"Table with number {table.Number} already exists");
        }

        var tableEntity = TableDTOs.Post.ToTable(table);

        _context.Tables.Add(tableEntity);
        await _context.SaveChangesAsync();

        return Ok(TableDTOs.Get.FromTable(tableEntity));
    }

    // POST: api/Table
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPost("add-many")]
    public async Task<ActionResult<TableDTOs.Get[]>> PostTable(TableDTOs.Post[] tables)
    {
        foreach (var table in tables)
        {
            if (!_context.Sectors.Any(s => s.Id == table.SectorId))
            {
                return BadRequest($"Sector with id {table.SectorId} not found");
            }
            if (_context.Tables.Any(t => t.Number == table.Number))
            {
                return BadRequest($"Table with number {table.Number} already exists");
            }
        }

        if (tables.Length != tables.DistinctBy(t => t.Number).Count())
        {
            return BadRequest("Table numbers must be unique");
        }

        var tableEntities = tables.Select(TableDTOs.Post.ToTable).ToList();

        _context.Tables.AddRange(tableEntities);
        await _context.SaveChangesAsync();

        return Ok(tableEntities.Select(TableDTOs.Get.FromTable).ToArray());
    }

    // DELETE: api/Table/5
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteTable(int? id)
    {
        var table = await _context.Tables.FindAsync(id);
        if (table == null)
        {
            return NotFound();
        }

        _context.Tables.Remove(table);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}
