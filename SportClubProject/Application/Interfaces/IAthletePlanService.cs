using SportClubProject.Application.DTOs;
using SportClubProject.Application.DTOs.AthletePlanDto;

namespace SportClubProject.Application.Interfaces
{
    public interface IAthletePlanService
    {

        AthletePlanResponseDto CreateAthletePlan(CreateAthletePlanRequestDto athletePlan);
        PagingResponseDto<AthletePlanResponseDto> ListAthletePlan(PagingParametersDto pagingParametersDto);
        AthletePlanResponseDto GetAthletePlanById(Guid Id);
        AthletePlanResponseDto UpdateAthletePlan(Guid Id, UpdateAthletePlanRequestDto athletePlan);
        AthletePlanResponseDto DeleteAthletePlan(Guid Id);
    }
}
