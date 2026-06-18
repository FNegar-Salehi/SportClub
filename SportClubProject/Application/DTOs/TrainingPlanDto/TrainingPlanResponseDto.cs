
namespace SportClubProject.Application.DTOs.TrainingPlanDto
{
    public class TrainingPlanResponseDto
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string Title { get; set; } = string.Empty;
        public string  Level { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;

        public Guid AthleteId { get; set; }
        public Guid TrainerId { get; set; }

    }
}

