using System.ComponentModel.DataAnnotations;

namespace SportClubProject.Application.DTOs.UserDto
{
    public class CreateUserRequestDto
    {
        public Guid BranchId { get; set; }


        [Required(ErrorMessage = "نام کاربری باید وارد شود")]
        [Display(Name = "نام کاربری")]
        public string UserName { get; set; } = string.Empty;


        [Required(ErrorMessage = "رمز عبور باید وارد شود")]
        [Display(Name = "رمز عبور")]
        public string Password { get; set; } = string.Empty;


        [Required(ErrorMessage = "نام باید حتما وارد شود")]
        [Display(Name = "نام")]
        public string FirstName { get; set; } = string.Empty;


        [Required(ErrorMessage = "نام خانوادگی باید حتما وارد شود")]
        [Display(Name = "نام خانوادگی")]
        public string LastName { get; set; } = string.Empty;


        [Required(ErrorMessage = "شماره تلفن باید حتما وارد شود")]
        [Display(Name = "شماره تلفن")]
        public string PhoneNumber { get; set; } = string.Empty;


        [Display(Name = "جنسیت")]
        public string Gender { get; set; } = string.Empty;

        public string Role { get; set; }= string.Empty;

    }
}
