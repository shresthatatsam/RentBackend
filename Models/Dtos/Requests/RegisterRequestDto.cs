namespace Rent.Models.Dtos.Requests
{
    public class RegisterRequestDto
    {
        public string Email { get; set; }
        public string Password { get; set; }

        public string FullName { get; set; }
        public DateTime? DateOfBirth { get; set; }
        public string Address { get; set; }
    }
}
