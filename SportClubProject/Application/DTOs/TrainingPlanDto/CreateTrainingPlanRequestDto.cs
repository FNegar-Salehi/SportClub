using System.ComponentModel.DataAnnotations;

namespace SportClubProject.Application.DTOs.TrainingPlanDto
{
    public class CreateTrainingPlanRequestDto
    {

        [Required(ErrorMessage = "عنوان باید حتما وارد شود")]
        [Display(Name = "عنوان")]
        public string Title { get; set; } = string.Empty;

        [Required(ErrorMessage = "سطح باید حتما وارد شود")]
        [Display(Name = "سطح")]
        public string Level { get; set; } = string.Empty;

        [Required(ErrorMessage = "توضیحات باید حتما وارد شود")]
        [Display(Name = "توضیحات")]
        public string Description { get; set; } = string.Empty;
        public Guid AthleteId { get; set; }
        public Guid TrainerId { get; set; }



    }
}
