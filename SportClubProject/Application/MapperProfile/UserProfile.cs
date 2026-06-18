using AutoMapper;
using SportClubProject.Application.DTOs.TrainingPlanDto;
using SportClubProject.Application.DTOs.UserDto;
using SportClubProject.Models.Entities;

namespace SportClubProject.Application.MapperProfile
{
    public class UserProfile : Profile
    {
        public UserProfile() {
            CreateMap<CreateUserRequestDto, User>();
            CreateMap<UpdateUserRequestDto, User>();
            CreateMap<User, UserResponseDto>();
        }
    }
}
