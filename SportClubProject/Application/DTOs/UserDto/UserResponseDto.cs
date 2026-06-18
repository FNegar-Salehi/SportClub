using SportClubProject.Models.Entities;

namespace SportClubProject.Application.DTOs.UserDto
{
    public class UserResponseDto
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public Guid BranchId { get; set; }
        public string UserName { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;
        public string Gender { get; set; } = string.Empty;

        public string Role { get; set; } = string.Empty;

        public virtual Branch Branch { get; set; } = null!;
    }
}
