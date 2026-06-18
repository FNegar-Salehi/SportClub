using AutoMapper;
using SportClubProject.Application.DTOs;
using SportClubProject.Application.DTOs.TrainerDto;
using SportClubProject.Application.Interfaces;
using SportClubProject.Infrastructure.Interfaces;
using SportClubProject.Models.Entities;

namespace SportClubProject.Application.Services
{
    public class TrainerService : ITrainerService
    {
        private readonly ITrainerRepository _repository;
        private readonly IMapper _mapper;

        public TrainerService(ITrainerRepository repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }
        public TrainerResponseDto CreateTrainer(CreateTrainerRequestDto trainer)
        {
            var trainerEntity = _mapper.Map<Trainer>(trainer);
            return _mapper.Map<TrainerResponseDto>(_repository.Create(trainerEntity));
        }

        public TrainerResponseDto DeleteTrainer(Guid Id)
        {
            return _mapper.Map<TrainerResponseDto>(_repository.Delete(Id));
        }
        public TrainerResponseDto GetTrainerById(Guid Id)
        {
            return _mapper.Map<TrainerResponseDto>(_repository.GetById(Id));
        }

        public TrainerResponseDto GetTrainerByUsername(string Username)
        {
            return _mapper.Map<TrainerResponseDto>(_repository.GetByUsername(Username));
        }

        public PagingResponseDto<TrainerResponseDto> ListTrainer(PagingParametersDto pagingParametersDto)
        {

            var result = _repository.GetList(pagingParametersDto);

            PagingResponseDto<TrainerResponseDto> response = new PagingResponseDto<TrainerResponseDto>()
            {
                PageSize = pagingParametersDto.PageSize,
                PageIndex = pagingParametersDto.PageIndex,
                TotalItems = result.totalItem,
                Data =  _mapper.Map<List<TrainerResponseDto>>(result.list)
            };
            return response;
        }


        public TrainerResponseDto Login(string username, string password)
        {
            var trainerForLogin = _mapper.Map<TrainerResponseDto>(_repository.GetByUsername(username));
            if (trainerForLogin == null)
                throw new Exception("Invalid credential");
            if (trainerForLogin.Password != password)
                throw new Exception("Invalid credential");
            return trainerForLogin;
        }
        public TrainerResponseDto UpdateTrainer(Guid Id, UpdateTrainerRequestDto trainer)
        {
            var TrainerEntity = _mapper.Map<Trainer>(trainer);
            return _mapper.Map<TrainerResponseDto>(_repository.Update(Id, TrainerEntity));
        }

    }
}
