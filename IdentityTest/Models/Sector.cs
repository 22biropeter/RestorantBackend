using System.ComponentModel.DataAnnotations;

namespace RestorantBackend.Models
{
    public class Sector
    {
        public int Id { get; set; }
        [Required]
        public int Number { get; set; }
        public string? Description { get; set; }

        [Required]
        public IList<Table> Tables { get; set; } = new List<Table>();

    }
}
