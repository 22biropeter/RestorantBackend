using IdentityTest.Models.Identity;
using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace RestorantBackend.DTOs
{
    public class IdentityDTOs
    {

        public class GetUser
        {
            [Required]
            public string Id { get; set; }
            public string? UserName { get; set; }
            [Required]
            public string Email { get; set; }
            public string? PhoneNumber { get; set; }

            public static GetUser FromUser(User user)
            {
                return new GetUser
                {
                    Id = user.Id,
                    UserName = user.UserName,
                    Email = user.Email,
                    PhoneNumber = user.PhoneNumber,
                };
            }
        }
    }
}
