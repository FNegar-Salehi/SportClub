using System.ComponentModel.DataAnnotations;

namespace SportClubProject.Application.DTOs.AthletePlanDto
{
    public class CreateAthletePlanRequestDto
    {
        public Guid AthleteId { get; set; }
        public Guid TrainerId { get; set; }
        public string CreateDate { get; set; } = string.Empty;

    }
}
