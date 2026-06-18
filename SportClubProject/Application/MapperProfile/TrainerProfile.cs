using AutoMapper;
using SportClubProject.Application.DTOs.TrainerDto;
using SportClubProject.Models.Entities;

namespace SportClubProject.Application.MapperProfile
{
    public class TrainerProfile : Profile
    {
        public TrainerProfile()
        {
            CreateMap<CreateTrainerRequestDto, Trainer>();
            CreateMap<UpdateTrainerRequestDto, Trainer>();
            CreateMap<Trainer, TrainerResponseDto>();

        }
    }
}

