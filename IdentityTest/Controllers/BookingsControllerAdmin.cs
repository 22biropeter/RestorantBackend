using IdentityTest.Data;
using IdentityTest.Models.Identity;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RestorantBackend.DTOs;
using RestorantBackend.Models;

[Route("api/[controller]")]
[ApiController]
[Authorize(Roles = "Admin")]
public class BookingsControllerAdmin : ControllerBase
{
    private readonly UserManager<User> _userManager;
    private readonly RestorantDbContext _context;
    public BookingsControllerAdmin(RestorantDbContext context, UserManager<User> userManager)
    {
        _context = context;
        _userManager = userManager;
    }

    // GET: api/Booking
    [HttpGet]
    public async Task<ActionResult<IEnumerable<BookingDTOs.AdminGet>>> GetBooking()
    {
        var userId = _userManager.GetUserId(User);

        var bookings = await _context.Bookings
            .Include(b => b.Tables)
            .Include(b => b.User)
            .ToListAsync();

        return bookings
            .Select(BookingDTOs.AdminGet.FromBooking)
            .ToList();
    }

    // GET: api/Booking/5
    [HttpGet("{id}")]
    public async Task<ActionResult<BookingDTOs.AdminGet>> GetBooking(int id)
    {
        var booking = await _context.Bookings
            .Include(b => b.Tables)
            .Include(b => b.User)
            .FirstOrDefaultAsync(b => b.Id == id);

        if (booking == null)
        {
            return NotFound();
        }

        return BookingDTOs.AdminGet.FromBooking(booking);
    }

    // PUT: api/Booking/5
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPut("modify/{id}")]
    public async Task<IActionResult> ModifyBooking(int? id, BookingDTOs.AdminPut bookingDTO)
    {

        var booking = await _context.Bookings.Include(b => b.Tables).FirstOrDefaultAsync(b => b.Id == id);

        if (booking == null)
        {
            return NotFound();
        }

        var user = await _userManager.GetUserAsync(User);
        var userId = _userManager.GetUserId(User);

        if (user == null || userId == null)
        {
            return BadRequest("User not found.");
        }

        var validation = await BookingsControllerUser.ValidateBookingAsync(0, _context, bookingDTO, userId, booking.Id);
        if (validation.Error != null)
            return BadRequest(validation.Error);

        BookingDTOs.AdminPut.SetBooking(booking, bookingDTO);
        booking.Tables = validation.Tables!;

        _context.Entry(booking).State = EntityState.Modified;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!BookingExists(id))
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

    // POST: api/Booking
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPost]
    public async Task<ActionResult<Booking>> PostBooking(BookingDTOs.AdminPost booking)
    {


        var validation = await BookingsControllerUser.ValidateBookingAsync(0, _context, booking, _userManager.GetUserId(User), booking.Id);
        if (validation.Error != null)
            return BadRequest(validation.Error);

        var newBooking = BookingDTOs.AdminPost.ToBooking(booking);
        _context.Bookings.Add(newBooking);
        await _context.SaveChangesAsync();

        return CreatedAtAction("GetBooking", new { id = newBooking.Id }, newBooking);
    }

    // DELETE: api/Booking/5
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteBooking(int? id)
    {
        var booking = await _context.Bookings.FindAsync(id);
        if (booking == null)
        {
            return NotFound();
        }

        _context.Bookings.Remove(booking);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    private bool BookingExists(int? id)
    {
        return _context.Bookings.Any(e => e.Id == id);
    }
}
