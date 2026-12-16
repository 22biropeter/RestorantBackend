using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RestorantBackend.DTOs;
using IdentityTest.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using IdentityTest.Models.Identity;

[Authorize]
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
    public async Task<ActionResult<IEnumerable<SectorDTOs.Get>>> GetSector()
    {
        Console.WriteLine(User.IsInRole("Admin"));
        var sectors = await _context.Sectors.Include(s => s.Tables).ToListAsync();
        return sectors.Select(SectorDTOs.Get.FromSector).ToList();
    }

    // GET: api/Sector/5
    [HttpGet("{id}")]
    public async Task<ActionResult<SectorDTOs.Get>> GetSector(int id)
    {
        var sector = await _context.Sectors.Include(s => s.Tables).FirstAsync(s => s.Id == id);

        if (sector == null)
        {
            return NotFound();
        }

        return SectorDTOs.Get.FromSector(sector);
    }

    [Authorize(Roles = "Admin")]
    // PUT: api/Sector/5
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPut("{id}")]
    public async Task<IActionResult> PutSector(int? id, SectorDTOs.Put sector)
    {
        if (!_context.Sectors.Any(e => e.Id == id))
        {
            return BadRequest($"Sector with id {id} not found");
        }

        var existingSector = await _context.Sectors.Include(s => s.Tables).FirstOrDefaultAsync(s => s.Id == id);

        SectorDTOs.Put.SetSelector(existingSector, sector);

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

    [Authorize(Roles = "Admin")]
    [HttpPut("clear/{id}")]
    public async Task<IActionResult> PutSector(int? id)
    {
        if (!_context.Sectors.Any(e => e.Id == id))
        {
            return BadRequest($"Sector with id {id} not found");
        }

        var existingSector = await _context.Sectors.Include(s => s.Tables).FirstOrDefaultAsync(s => s.Id == id);

        existingSector.Tables.Clear();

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
    [Authorize(Roles = "Admin")]
    [HttpPost]
    public async Task<ActionResult<SectorDTOs.Get>> PostSector(SectorDTOs.Post sectorPostDTO)
    {
        var sector = SectorDTOs.Post.ToSector(sectorPostDTO);
        _context.Sectors.Add(sector);
        await _context.SaveChangesAsync();

        return CreatedAtAction("GetSector", new { id = sector.Id }, SectorDTOs.Get.FromSector(sector));
    }

    // DELETE: api/Sector/5
    [Authorize(Roles = "Admin")]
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
