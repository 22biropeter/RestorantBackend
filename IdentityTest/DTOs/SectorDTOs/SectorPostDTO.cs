using Microsoft.AspNetCore.Mvc;
using RestorantBackend.Models;

namespace RestorantBackend.DTOs.SectorDTOs
{
    [ModelMetadataType(typeof(Sector))]
    public class SectorPostDTO
    {
        public int Number { get; set; }
        public string? Description { get; set; }

        public static Sector ToSector(SectorPostDTO sectorPostDTO)
        {
            return new Sector
            {
                Number = sectorPostDTO.Number,
                Description = sectorPostDTO.Description,
                Tables = new List<Table>()
            };
        }
    }
}
