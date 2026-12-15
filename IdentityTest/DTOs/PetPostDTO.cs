using IdentityTest.Models;
using Microsoft.AspNetCore.Mvc;

namespace IdentityTest.DTOs
{
    [ModelMetadataType(typeof(Pet))]
    public class PetPostDTO
    {
        public string Name { get; set; }
    }
}
