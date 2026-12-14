using Microsoft.AspNetCore.Identity;

namespace GymManagmentSystemG01.Entities.Identity
{
    public class ApplicationUser: IdentityUser
    {
        public string FristName { get; set; } = null!;
        public string LastName { get; set; } = null!;
    }
}
