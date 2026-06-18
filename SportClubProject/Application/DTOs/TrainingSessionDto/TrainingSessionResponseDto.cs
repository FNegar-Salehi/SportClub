
namespace SportClubProject.Application.DTOs.TrainingSessionDto
{
    public class TrainingSessionResponseDto
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string Title { get; set; } = string.Empty;
        public int Capacity { get; set; }
        public string StartTime { get; set; } = string.Empty;
        public string EndTime { get; set; } = string.Empty;
        public Guid BranchId { get; set; }
        public Guid TrainerId { get; set; }

    }
}

