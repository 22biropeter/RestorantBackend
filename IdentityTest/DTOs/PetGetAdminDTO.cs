using IdentityTest.Models;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace IdentityTest.DTOs
{
    [ModelMetadataType(typeof(Pet))]
    public class PetGetAdminDTO
    {
        public int Id { get; set; }
        [Required]
        public string Name { get; set; }
        [Required]
        public string UserId { get; set; }
    }
}
