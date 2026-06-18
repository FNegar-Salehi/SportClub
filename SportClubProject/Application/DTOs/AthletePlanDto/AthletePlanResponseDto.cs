namespace SportClubProject.Application.DTOs.AthletePlanDto
{
    public class AthletePlanResponseDto
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public Guid AthleteId { get; set; }
        public Guid TrainerId { get; set; }
        public string AthletePlanDate { get; set; } = string.Empty;
    }
}
