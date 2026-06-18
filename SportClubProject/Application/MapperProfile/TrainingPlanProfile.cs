using AutoMapper;
using SportClubProject.Application.DTOs.TrainerDto;
using SportClubProject.Application.DTOs.TrainingPlanDto;
using SportClubProject.Models.Entities;

namespace SportClubProject.Application.MapperProfile
{
    public class TrainingPlanProfile : Profile
    {
        public TrainingPlanProfile()
        {
            CreateMap<CreateTrainingPlanRequestDto, TrainingPlan>();
            CreateMap<UpdateTrainingPlanRequestDto, TrainingPlan>();
            CreateMap<TrainingPlan, TrainingPlanResponseDto>();
        }
    }
}
