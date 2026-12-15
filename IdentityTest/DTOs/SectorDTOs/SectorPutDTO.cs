using Microsoft.AspNetCore.Mvc;
using RestorantBackend.Models;
using System.ComponentModel.DataAnnotations;

namespace RestorantBackend.DTOs.SectorDTOs
{
    [ModelMetadataType(typeof(Sector))]
    public class SectorPutDTO
    {
        public int Number { get; set; }
        public string? Description { get; set; }

        public static void SetSelector(Sector sector, SectorPutDTO selectorPutDTO)
        {
            sector.Number = selectorPutDTO.Number;
            sector.Description = selectorPutDTO.Description;
        }
    }
}
