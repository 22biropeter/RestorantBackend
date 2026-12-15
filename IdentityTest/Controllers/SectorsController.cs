using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RestorantBackend.Models;
using IdentityTest.Data;
using Microsoft.AspNetCore.Authorization;
using RestorantBackend.DTOs.SectorDTOs;
using Microsoft.AspNetCore.Identity;
using IdentityTest.Models.Identity;

[Authorize(Roles = "Admin")]
[Route("api/[controller]")]
[ApiController]
public class SectorsController : ControllerBase
{
    private readonly RestorantDbContext _context;
    private readonly UserManager<User> _userManager;
    public SectorsController(RestorantDbContext context, UserManager<User> userManager)
    {
        _context = context;
        _userManager = userManager;
    }

    // GET: api/Sector
    [HttpGet]
    public async Task<ActionResult<IEnumerable<SectorGetDTO>>> GetSector()
    {
        var sectors = await _context.Sectors.ToListAsync();
        return sectors.Select(SectorGetDTO.FromSector).ToList();
    }

    // GET: api/Sector/5
    [HttpGet("{id}")]
    public async Task<ActionResult<SectorGetDTO>> GetSector(int id)
    {
        var sector = await _context.Sectors.FindAsync(id);

        if (sector == null)
        {
            return NotFound();
        }

        return SectorGetDTO.FromSector(sector);
    }

    // PUT: api/Sector/5
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPut("{id}")]
    public async Task<IActionResult> PutSector(int? id, SectorPutDTO sector)
    {
        if (!_context.Sectors.Any(e => e.Id == id))
        {
            return BadRequest($"Sector with id {id} not found");
        }

        var existingSector = await _context.Sectors.FindAsync(id);

        SectorPutDTO.SetSelector(existingSector, sector);

        _context.Entry(existingSector).State = EntityState.Modified;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!SectorExists(id))
            {
                return NotFound();
            }
            else
            {
                throw;
            }
        }

        return NoContent();
    }

    // POST: api/Sector
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPost]
    public async Task<ActionResult<SectorGetDTO>> PostSector(SectorPostDTO sectorPostDTO)
    {
        var sector = SectorPostDTO.ToSector(sectorPostDTO);
        _context.Sectors.Add(sector);
        await _context.SaveChangesAsync();

        return CreatedAtAction("GetSector", new { id = sector.Id }, SectorGetDTO.FromSector(sector));
    }

    // DELETE: api/Sector/5
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteSector(int? id)
    {
        var sector = await _context.Sectors.FindAsync(id);
        if (sector == null)
        {
            return NotFound();
        }

        _context.Sectors.Remove(sector);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    private bool SectorExists(int? id)
    {
        return _context.Sectors.Any(e => e.Id == id);
    }
}
