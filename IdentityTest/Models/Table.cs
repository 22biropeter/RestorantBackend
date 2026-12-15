using System.ComponentModel.DataAnnotations;

namespace RestorantBackend.Models
{
    public class Table
    {
        public int Id { get; set; }
        [Required]
        [Range(1, 1000)]
        public int Number { get; set; }
        [Required]
        [Range(1, 10)]
        public int Capacity { get; set; }
        [Required]
        public bool IsAvailable { get; set; } = true;
        [Required]
        public int SectorId { get; set; }

        public Sector? Sector { get; set; }
        public IList<Booking> Bookings { get; set; }

    }
}
