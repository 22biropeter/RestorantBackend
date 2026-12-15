using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using RestorantBackend.Models;
using System.ComponentModel.DataAnnotations;

namespace IdentityTest.Models.Identity
{
    public class User : IdentityUser
    {
        public List<Booking>? Bookings { get; set; }


        //[Required(ErrorMessage = "Phone number is required.")]
        //[Phone(ErrorMessage = "Invalid phone number format.")]
        //public override string? PhoneNumber { get; set; }
    }
}
