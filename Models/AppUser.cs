using Microsoft.AspNetCore.Identity;

namespace Rent.Models
{
    public class AppUser : IdentityUser
    {
        public string FullName { get; set; }
        public DateTime? DateOfBirth { get; set; }
        public string ProfilePictureUrl { get; set; }

        public string Document {  get; set; }

        public string Address { get; set; }
        public bool IsActive { get; set; } = true;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? LastLogin { get; set; }
        public double? LastLoginLatitude { get; set; }
        public double? LastLoginLongitude { get; set; }
        public DateTime? LastLocationUpdate { get; set; }
    }
}
