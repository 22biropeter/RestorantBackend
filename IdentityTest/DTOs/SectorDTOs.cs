using Microsoft.AspNetCore.Mvc;
using RestorantBackend.Models;

namespace RestorantBackend.DTOs
{
    public class SectorDTOs
    {

        [ModelMetadataType(typeof(Sector))]
        public class Get
        {
            public int Id { get; set; }
            public int Number { get; set; }
            public string? Description { get; set; }
            public IList<TableDTOs.GetForSector> Tables { get; set; }

            public static Get FromSector(Sector sector)
            {
                return new Get
                {
                    Id = sector.Id,
                    Number = sector.Number,
                    Description = sector.Description,
                    Tables = sector.Tables.Select(TableDTOs.GetForSector.FromTable).ToList()
                };
            }
        }

        [ModelMetadataType(typeof(Sector))]
        public class Post
        {
            public int Number { get; set; }
            public string? Description { get; set; }

            public static Sector ToSector(Post sectorPostDTO)
            {
                return new Sector
                {
                    Number = sectorPostDTO.Number,
                    Description = sectorPostDTO.Description,
                    Tables = new List<Table>()
                };
            }
        }

        [ModelMetadataType(typeof(Sector))]
        public class Put
        {
            public int Number { get; set; }
            public string? Description { get; set; }

            public static void SetSelector(Sector sector, Put sectorPutDTO)
            {
                sector.Number = sectorPutDTO.Number;
                sector.Description = sectorPutDTO.Description;
            }
        }
    }
}
