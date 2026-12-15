using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using RestorantBackend.Models;

namespace RestorantBackend.DTOs.TableDTOs
{
    [ModelMetadataType(typeof(Table))]
    public class TableGetForSectorDTO
    {
        public int Id { get; set; }
        public int Number { get; set; }
        public int Capacity { get; set; }
        public bool IsAvailable { get; set; } = true;

        public static TableGetForSectorDTO FromTable(Table table)
        {
            return new TableGetForSectorDTO
            {
                Id = table.Id,
                Number = table.Number,
                Capacity = table.Capacity,
                IsAvailable = table.IsAvailable
            };
        }
    }
}
