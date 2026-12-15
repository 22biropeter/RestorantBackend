using Microsoft.AspNetCore.Identity;

namespace IdentityTest.Models.Identity
{
    public class User : IdentityUser
    {
        public List<Pet> Pets { get; set; } = new();
    }
}
