namespace Rent.Models.Dtos.Responses
{
    public class UserProfileResponseDto
    {
        public string Id { get; set; }
        public string Email { get; set; }
        public string FullName { get; set; }
        public string ProfilePictureUrl { get; set; }
        public double? LastLoginLatitude { get; set; }
        public double? LastLoginLongitude { get; set; }
        public List<string> Roles { get; set; } = new();
    }
}
