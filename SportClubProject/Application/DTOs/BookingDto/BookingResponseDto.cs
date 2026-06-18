namespace SportClubProject.Application.DTOs.BookingDto
{
    public class BookingResponseDto
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public Guid AthleteId { get; set; }
        public Guid TrainingSessionId { get; set; }
        public string BookingDate { get; set; } = string.Empty;
    }
}
