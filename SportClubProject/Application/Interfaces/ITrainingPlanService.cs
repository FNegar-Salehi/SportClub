using SportClubProject.Application.DTOs;
using SportClubProject.Application.DTOs.TrainerDto;
using SportClubProject.Application.DTOs.TrainingPlanDto;
using SportClubProject.Models.Entities;

namespace SportClubProject.Application.Interfaces
{
    public interface ITrainingPlanService
    {
        TrainingPlanResponseDto CreateTrainingPlan(CreateTrainingPlanRequestDto trainingPlan);
        PagingResponseDto<TrainingPlanResponseDto> ListTrainingPlan(PagingParametersDto pagingParametersDto);
        TrainingPlanResponseDto GetTrainingPlanById(Guid Id);
        TrainingPlanResponseDto UpdateTrainingPlan(Guid Id, UpdateTrainingPlanRequestDto trainingPlan);
        TrainingPlanResponseDto DeleteTrainingPlan(Guid Id);

    }
}
