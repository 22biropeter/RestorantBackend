using IdentityTest.Models.Identity;
using System.ComponentModel.DataAnnotations;
using System.Runtime.CompilerServices;

namespace RestorantBackend.Models
{
    public class Booking
    {
        public int Id { get; set; }
        [Required]
        public string UserId { get; set; }
        [Required]
        public DateTime CreatedAt { get; set; }
        [Required]
        public DateTime BookedDate { get; set; }
        [Required]
        public int Hours { get; set; }
        [Required]
        [Range(1, 100)]
        public int Guests { get; set; }
        [Required]
        public bool isCanceled { get; set; } = false;

        [Required]
        public IList<Table> Tables { get; set; }
        [Required]
        public User User { get; set; }
    }
}
