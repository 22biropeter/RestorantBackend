using Microsoft.AspNetCore.Mvc;
using RestorantBackend.DTOs.TableDTOs;
using RestorantBackend.Models;
using System.ComponentModel.DataAnnotations;

namespace RestorantBackend.DTOs.SectorDTOs
{
    [ModelMetadataType(typeof(Sector))]
    public class SectorGetDTO
    {
        public int Id { get; set; }
        public int Number { get; set; }
        public string? Description { get; set; }
        public IList<TableGetForSectorDTO> Tables { get; set; }

        public static SectorGetDTO FromSector(Sector sector)
        {
            return new SectorGetDTO
            {
                Id = sector.Id,
                Number = sector.Number,
                Description = sector.Description,
                Tables = sector.Tables.Select(TableGetForSectorDTO.FromTable).ToList()
            };
        }
    }
}
