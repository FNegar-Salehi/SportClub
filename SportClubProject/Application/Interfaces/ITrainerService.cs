using SportClubProject.Application.DTOs;
using SportClubProject.Application.DTOs.TrainerDto;

namespace SportClubProject.Application.Interfaces
{
    public interface ITrainerService
    {
        TrainerResponseDto CreateTrainer(CreateTrainerRequestDto trainer);
        PagingResponseDto<TrainerResponseDto> ListTrainer(PagingParametersDto pagingParametersDto);
        TrainerResponseDto GetTrainerById(Guid Id);
        TrainerResponseDto GetTrainerByUsername(string Username);
        TrainerResponseDto UpdateTrainer(Guid Id, UpdateTrainerRequestDto trainer);
        TrainerResponseDto DeleteTrainer(Guid Id);

        TrainerResponseDto Login(string username, string password);
    }
}
