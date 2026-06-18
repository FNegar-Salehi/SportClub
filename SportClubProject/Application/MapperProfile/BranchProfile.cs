using AutoMapper;
using SportClubProject.Application.DTOs.BranchDto;
using SportClubProject.Application.DTOs.TrainerDto;
using SportClubProject.Models.Entities;

namespace SportClubProject.Application.MapperProfile
{
    public class BranchProfile : Profile
    {
        public BranchProfile()
        {
            CreateMap<CreateBranchRequestDto, Branch>();
            CreateMap<UpdateBranchRequestDto, Branch>();
            CreateMap<Branch, BranchResponseDto>();
        }
    }
}

