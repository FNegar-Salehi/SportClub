using SportClubProject.Application.DTOs;
using SportClubProject.Application.DTOs.TrainerDto;
using SportClubProject.Application.DTOs.TrainingSessionDto;
using SportClubProject.Models.Entities;

namespace SportClubProject.Application.Interfaces
{
    public interface ITrainingSessionService
    {
        TrainingSessionResponseDto CreateTrainingSession(CreateTrainingSessionRequestDto trainingSession);
        PagingResponseDto<TrainingSessionResponseDto> ListTrainingSession(PagingParametersDto pagingParametersDto);
        TrainingSessionResponseDto GetTrainingSessionById(Guid Id);
        TrainingSessionResponseDto UpdateTrainingSession(Guid Id, UpdateTrainingSessionRequestDto trainingSession);
        TrainingSessionResponseDto DeleteTrainingSession(Guid Id);

    }
}
