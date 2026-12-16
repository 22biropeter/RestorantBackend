using Microsoft.AspNetCore.Mvc;
using RestorantBackend.Models;

namespace RestorantBackend.DTOs
{
    public class TableDTOs
    {
        [ModelMetadataType(typeof(Table))]
        public class GetForSector
        {
            public int Id { get; set; }
            public int Number { get; set; }
            public int Capacity { get; set; }
            public bool IsAvailable { get; set; } = true;

            public static GetForSector FromTable(Table table)
            {
                return new GetForSector
                {
                    Id = table.Id,
                    Number = table.Number,
                    Capacity = table.Capacity,
                    IsAvailable = table.IsAvailable
                };
            }
        }
    }
}
