using Microsoft.AspNetCore.Identity;
using RestorantBackend.Models;

namespace IdentityTest.Models.Identity
{
    public class User : IdentityUser
    {
        public List<Booking>? Bookings { get; set; }
    }
}
