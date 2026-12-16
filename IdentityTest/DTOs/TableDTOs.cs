using Microsoft.AspNetCore.Mvc;
using RestorantBackend.Models;

namespace RestorantBackend.DTOs
{
    public class TableDTOs
    {
        [ModelMetadataType(typeof(Table))]
        public class Post
        {
            public int Number { get; set; }
            public int Capacity { get; set; }
            public int SectorId { get; set; }

            public static Table ToTable(Post tablePostDTO)
            {
                return new Table
                {
                    Number = tablePostDTO.Number,
                    Capacity = tablePostDTO.Capacity,
                    SectorId = tablePostDTO.SectorId
                };
            }
        }

        [ModelMetadataType(typeof(Table))]
        public class Get
        {
            public int Id { get; set; }
            public int Number { get; set; }
            public int Capacity { get; set; }

            public static Get FromTable(Table table)
            {
                return new Get
                {
                    Id = table.Id,
                    Number = table.Number,
                    Capacity = table.Capacity
                };
            }
        }
    }
}
