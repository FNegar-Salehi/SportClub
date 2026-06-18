using SportClubProject.Application.DTOs;
using SportClubProject.Models.Entities;

namespace SportClubProject.Infrastructure.Interfaces
{
    public interface ITrainingSessionRepository
    {
        (List<TrainingSession> list, int totalItem) GetList(PagingParametersDto pagingParametersDto);
        TrainingSession GetById(Guid Id);
        TrainingSession Create(TrainingSession trainingSession);
        TrainingSession Update(Guid Id, TrainingSession trainingSession);
        TrainingSession Delete(Guid Id);
    }
}
