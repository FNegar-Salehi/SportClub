using System.ComponentModel.DataAnnotations;

namespace SportClubProject.Application.DTOs.TrainerDto
{
    public class CreateTrainerRequestDto
    {

        [Required(ErrorMessage = "نام کاربری باید وارد شود")]
        [Display(Name = "نام کاربری")]
        public string UserName { get; set; } = string.Empty;


        [Required(ErrorMessage = "رمز عبور باید وارد شود")]
        [Display(Name = "رمز عبور")]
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
