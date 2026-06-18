using System.ComponentModel.DataAnnotations;

namespace SportClubProject.Application.DTOs.BookingDto
{
    public class UpdateBookingRequestDto
    {
        public Guid BranchId { get; set; }
        public Guid AthleteId { get; set; }
        public Guid TrainingSessionId { get; set; }

 

    }
}
