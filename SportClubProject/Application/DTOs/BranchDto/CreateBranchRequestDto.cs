using System.ComponentModel.DataAnnotations;

namespace SportClubProject.Application.DTOs.BranchDto
{
    public class CreateBranchRequestDto
    {

        [Required(ErrorMessage = "نام باید حتما وارد شود")]
        [Display(Name = "نام")]
        public string Name { get; set; } = string.Empty;


        [Required(ErrorMessage = "شماره تلفن باید حتما وارد شود")]
        [Display(Name = "شماره تلفن")]
        public string Phone { get; set; } = string.Empty;


        [Required(ErrorMessage = "آدرس باید حتما وارد شود")]
        [Display(Name = "نام خانوادگی")]
        public string Address { get; set; } = string.Empty;

    }
}
