using SportClubProject.Application.DTOs;
using SportClubProject.Application.DTOs.AthleteDto;

namespace SportClubProject.Application.Interfaces
{
    public interface IAthleteService
    {
        /// <summary>
        /// ثبت ورزشکار جدید
        /// </summary>
        /// <param name="athlete">مشخصات ورزشکار</param>
        /// <returns></returns>
        AthleteResponseDto CreateAthlete(CreateAthleteRequestDto athlete);
        PagingResponseDto<AthleteResponseDto> ListAthlete(PagingParametersDto pagingParametersDto);
        AthleteResponseDto GetAthleteById(Guid Id);
        AthleteResponseDto GetAthleteByUsername(string Username);
        AthleteResponseDto UpdateAthlete(Guid Id, UpdateAthleteRequestDto athlete);
        AthleteResponseDto DeleteAthlete(Guid Id);

        /// <summary>
        /// ورود ورزشکاران
        /// </summary>
        /// <param name="username"></param>
        /// <param name="password"></param>
        /// <returns></returns>
        AthleteResponseDto Login(string username, string password);
    }
}
