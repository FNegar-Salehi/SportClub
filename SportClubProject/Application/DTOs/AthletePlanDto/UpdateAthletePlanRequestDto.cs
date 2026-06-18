using System.ComponentModel.DataAnnotations;

namespace SportClubProject.Application.DTOs.AthletePlanDto
{
    public class UpdateAthletePlanRequestDto
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public Guid AthleteId { get; set; }
        public Guid TrainerId { get; set; }
    }
}
