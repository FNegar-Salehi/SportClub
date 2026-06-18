using AutoMapper;
using SportClubProject.Application.Converter;
using SportClubProject.Application.DTOs.AthleteDto;
using SportClubProject.Models.Entities;

namespace SportClubProject.Application.MapperProfile
{
    public class AthleteProfile : Profile
    {
        public AthleteProfile()
        {
            CreateMap<CreateAthleteRequestDto, Athlete>();
            CreateMap<UpdateAthleteRequestDto, Athlete>();

            CreateMap<Athlete, AthleteResponseDto>().
                ForMember(s => s.RegisterDate, opt =>
                {
                    opt.ConvertUsing(new GregorianToPersianConverter(), o => o.RegisterDate);
                });
        }
    }
}
