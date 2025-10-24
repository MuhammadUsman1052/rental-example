namespace RentalSystem.DTOS
{
    public class UserDto
    {
        public int UserId { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
        public string userRole { get; set; }
        public string PhoneNumber { get; set; }
        public IFormFile UserPic { get; set; }
        public string CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }
    }
}
