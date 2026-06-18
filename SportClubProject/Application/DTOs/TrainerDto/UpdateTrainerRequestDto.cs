using System.ComponentModel.DataAnnotations;

namespace SportClubProject.Application.DTOs.TrainerDto
{
    public class UpdateTrainerRequestDto
    {

        [Display(Name = "نام کاربری")]
        [Required(ErrorMessage = "نام کاربری باید وارد شود")]
        public string UserName { get; set; } = string.Empty;


        [Display(Name = "رمز عبور")]
        [Required(ErrorMessage = "رمز عبور باید وارد شود")]
        public string Password { get; set; } = string.Empty;


        [Required(ErrorMessage = "نام باید وارد شود")]
        [Display(Name = "نام")]
        public string FirstName { get; set; } = string.Empty;


        [Required(ErrorMessage = "نام خانوادگی باید وارد شود")]
        [Display(Name = "نام خانوادگی")]
        public string LastName { get; set; } = string.Empty;


        [Required(ErrorMessage = "شماره تلفن باید وارد شود")]
        [Display(Name = "شماره تلفن")]
        public string PhoneNumber { get; set; } = string.Empty;


        [Display(Name = "تخصص")]
        public string Speciality { get; set; } = string.Empty;
    }
}
