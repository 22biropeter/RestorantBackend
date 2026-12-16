using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RestorantBackend.Models;
using IdentityTest.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using IdentityTest.Models.Identity;
using RestorantBackend.DTOs;

[Route("api/[controller]")]
[ApiController]
[Authorize]
public class BookingsControllerUser : ControllerBase
{
    private readonly RestorantDbContext _context;
    private readonly UserManager<User> _userManager;
    private readonly int _hoursInAdvance = 24; // Number of hours in advance required for booking

    public BookingsControllerUser(RestorantDbContext context, UserManager<User> userManager)
    {
        _context = context;
        _userManager = userManager;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<BookingDTOs.UserGet>>> GetBooking()
    {
        var userId = _userManager.GetUserId(User);

        var bookings = await _context.Bookings
            .Where(b => b.UserId == userId)
            .Include(b => b.Tables)
            .ToListAsync();

        return bookings
            .Select(BookingDTOs.UserGet.FromBooking)
            .ToList();
    }

    // GET: api/Booking
    [HttpGet("not-available")]
    public async Task<ActionResult<IEnumerable<BookingDTOs.NotAvailable>>> GetNotAvailable()
    {
        var userId = _userManager.GetUserId(User);

        var na = new BookingDTOs.NotAvailable{ BookedDates =
            await _context.Bookings
                .Select(b => new BookingDTOs.NA(
                    b.Tables.Select(t => t.Id).ToArray(),
                    b.BookedDate,
                    b.BookedDate.AddHours(b.Hours)))
                .ToListAsync()
        };

        return Ok(na);
    }

    // GET: api/Booking/5
    [HttpGet("{id}")]
    public async Task<ActionResult<BookingDTOs.UserGet>> GetBooking(int id)
    {
        var userId = _userManager.GetUserId(User);

        var booking = await _context.Bookings.Where(b => b.UserId == userId).FirstOrDefaultAsync(b => b.Id == id);

        if (booking == null)
        {
            return NotFound();
        }

        return BookingDTOs.UserGet.FromBooking(booking);
    }

    // PUT: api/Booking/5
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPut("modify/{id}")]
    public async Task<IActionResult> ModifyBooking(int? id, BookingDTOs.UserPut bookingDTO)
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

        var validation = await BookingsControllerUser.ValidateBookingAsync(_hoursInAdvance, _context, bookingDTO, userId, booking.Id);
        if (validation.Error != null)
            return BadRequest(validation.Error);

        BookingDTOs.UserPut.SetBooking(booking, bookingDTO);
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
    [HttpPost("book")]
    public async Task<ActionResult<BookingDTOs.UserGet>> CreateBooking(BookingDTOs.UserPost bookingDTO)
    {

        var user = await _userManager.GetUserAsync(User);
        var userId = _userManager.GetUserId(User);

        if (user == null || userId == null)
        {
            return BadRequest("User not found.");
        }

        var validation = await BookingsControllerUser.ValidateBookingAsync(1, _context, bookingDTO, userId);
        if (validation.Error != null)
            return BadRequest(validation.Error);

        var booking = new Booking
        {
            BookedDate = bookingDTO.BookedDate,
            Hours = bookingDTO.Hours,
            Guests = bookingDTO.Guests,
            Tables = validation.Tables!,
            CreatedAt = DateTime.UtcNow,
            UserId = userId,
            User = user
        };


        _context.Bookings.Add(booking);
        await _context.SaveChangesAsync();

        return Ok(BookingDTOs.UserGet.FromBooking(booking));
    }

    // PUT: api/Booking/5
    [HttpPut("cancel/{id}")]
    public async Task<IActionResult> CancelBooking(int? id)
    {
        var booking = await _context.Bookings.FindAsync(id);
        if (booking == null)
        {
            return NotFound();
        }

        booking.isCanceled = true;
        _context.Bookings.Update(booking);

        await _context.SaveChangesAsync();

        return NoContent();
    }

    private bool BookingExists(int? id)
    {
        return _context.Bookings.Any(e => e.Id == id);
    }

    public static async Task<(string? Error, List<Table>? Tables)> ValidateBookingAsync(
        int hoursInAdvance,
        RestorantDbContext context,
        IBookingPutPost bookingDTO,
        string userId,
        int? bookingId = null)
    {
        if (bookingDTO.BookedDate < DateTime.UtcNow + TimeSpan.FromHours(hoursInAdvance))
            return ($"You must book at least {hoursInAdvance} hours in advance.", null);

        if (bookingDTO.Hours <= 0)
            return ("Booking duration must be greater than zero.", null);

        if (bookingDTO.TableIds == null || bookingDTO.TableIds.Count == 0)
            return ("At least one table must be selected.", null);

        if (bookingDTO.Guests <= 0)
            return ("Guest count must be greater than zero.", null);

        if (bookingDTO.TableIds.Count != bookingDTO.TableIds.Distinct().Count())
            return ("A table cannot be selected more than once.", null);

        var tables = await context.Tables
            .Where(table => bookingDTO.TableIds.Contains(table.Id))
            .ToListAsync();

        if (tables.Count != bookingDTO.TableIds.Count)
        {
            var foundTableIds = tables.Select(table => table.Id).ToHashSet();
            var missingTableIds = bookingDTO.TableIds
                .Where(id => !foundTableIds.Contains(id));

            return ($"The following tables do not exist: {string.Join(", ", missingTableIds)}.", null);
        }

        var totalCapacity = tables.Sum(table => table.Capacity);
        if (totalCapacity < bookingDTO.Guests)
            return ($"The selected tables can accommodate {totalCapacity} guests, but {bookingDTO.Guests} guests were requested.", null);

        var bookingEnd = bookingDTO.BookedDate.AddHours(bookingDTO.Hours);
        var activeBookings = context.Bookings
            .Where(booking => !booking.isCanceled);

        if (bookingId.HasValue)
        {
            if (await context.Bookings.FindAsync(bookingId.Value) is { isCanceled: true })
                return ("This booking has been canceled, therefore cannot be modified.", tables);
        }

        if (bookingId.HasValue)
            activeBookings = activeBookings.Where(booking => booking.Id != bookingId.Value);

            var hasUserBookingConflict = await activeBookings
            .Where(booking => booking.UserId == userId)
            .AnyAsync(booking =>
                booking.BookedDate < bookingEnd &&
                booking.BookedDate.AddHours(booking.Hours) > bookingDTO.BookedDate);

        if (hasUserBookingConflict)
            return ("You already have a booking during this time.", null);

        var tableIds = tables.Select(table => table.Id).ToList();
        var hasTableBookingConflict = await activeBookings
            .Where(booking =>
                booking.BookedDate < bookingEnd &&
                booking.BookedDate.AddHours(booking.Hours) > bookingDTO.BookedDate)
            .AnyAsync(booking => booking.Tables.Any(table => tableIds.Contains(table.Id)));

        if (hasTableBookingConflict)
            return ("At least one selected table is already booked during this time.", null);

        return (null, tables);
    }
}
