using System.ComponentModel.DataAnnotations;

namespace SportClubProject.Application.DTOs.TrainingSessionDto
{
    public class CreateTrainingSessionRequestDto
    {

        [Required(ErrorMessage = "عنوان باید حتما وارد شود")]
        [Display(Name = "عنوان")]
        public string Title { get; set; } = string.Empty;

        [Required(ErrorMessage = "ظرفیت باید حتما وارد شود")]
        [Display(Name = "ظرفیت")]
        public int Capacity { get; set; }

        public Guid BranchId { get; set; }
        public Guid TrainerId { get; set; }



    }
}
