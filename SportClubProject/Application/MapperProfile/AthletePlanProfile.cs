using AutoMapper;
using SportClubProject.Application.Converter;
using SportClubProject.Application.DTOs.AthletePlanDto;
using SportClubProject.Models.Entities;

namespace SportClubProject.Application.MapperProfile
{
    public class AthletePlanProfile : Profile
    {
        public AthletePlanProfile()
        {
            CreateMap<CreateAthletePlanRequestDto, AthletePlan>();
            CreateMap<UpdateAthletePlanRequestDto, AthletePlan>();

            CreateMap<AthletePlan, AthletePlanResponseDto>().
                ForMember(ap => ap.AthletePlanDate, opt =>
                {
                    opt.ConvertUsing(new GregorianToPersianConverter(), o => o.CreateDate);
                });
        }
    }
}
