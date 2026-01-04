namespace Rent.Models.Dtos.Responses
{
    public class AuthResponseDto
    {
        public string Token { get; set; }
        public DateTime Expiration { get; set; }

        public UserProfileResponseDto User { get; set; }
    }
}
