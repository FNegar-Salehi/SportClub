using AutoMapper;
using SportClubProject.Application.Converter;
using SportClubProject.Application.DTOs.TrainingSessionDto;
using SportClubProject.Models.Entities;

namespace SportClubProject.Application.MapperProfile
{
    public class TrainingSessionProfile : Profile
    {
        public TrainingSessionProfile()
        {
            CreateMap<CreateTrainingSessionRequestDto, TrainingSession>();
            CreateMap<UpdateTrainingSessionRequestDto, TrainingSession>();

           CreateMap<TrainingSession, TrainingSessionResponseDto>().
                ForMember(s => s.StartTime, opt =>
                {
                    opt.ConvertUsing(new GregorianToPersianConverter(), o => o.StartTime);
                });

            CreateMap<TrainingSession, TrainingSessionResponseDto>().
              ForMember(s => s.EndTime, opt =>
              {
                  opt.ConvertUsing(new GregorianToPersianConverter(), o => o.EndTime);
              });
        }
    }
}
