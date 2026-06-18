using SportClubProject.Application.DTOs;
using SportClubProject.Application.DTOs.UserDto;

namespace SportClubProject.Application.Interfaces
{
    public interface IUserService
    {
        UserResponseDto CreateUser(CreateUserRequestDto user);
        PagingResponseDto<UserResponseDto> ListUser(PagingParametersDto pagingParametersDto);
        UserResponseDto GetUserById(Guid Id);
        UserResponseDto GetUserByUsername(string Username);
        UserResponseDto UpdateUser(Guid Id, UpdateUserRequestDto user);
        UserResponseDto DeleteUser(Guid Id);
        UserResponseDto Login(string username, string password);
       
    }
}
