namespace SportClubProject.Application.DTOs.BookingDto
{
    public class CreateBookingRequestDto
    {
        public Guid AthleteId { get; set; }
        public Guid TrainingSessionId { get; set; }
        public string CreateDate { get; set; } = string.Empty;
    }
}
