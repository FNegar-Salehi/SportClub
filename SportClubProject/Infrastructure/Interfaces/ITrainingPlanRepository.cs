using SportClubProject.Application.DTOs;
using SportClubProject.Models.Entities;

namespace SportClubProject.Infrastructure.Interfaces
{
    public interface ITrainingPlanRepository
    {
        (List<TrainingPlan> list, int totalItem) GetList(PagingParametersDto pagingParametersDto);
        TrainingPlan GetById(Guid Id);
        TrainingPlan Create(TrainingPlan trainingPlan);
        TrainingPlan Update(Guid Id, TrainingPlan trainingPlan);
        TrainingPlan Delete(Guid Id);
    }
}
