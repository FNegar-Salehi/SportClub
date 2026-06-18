using AutoMapper;
using SportClubProject.Application.DTOs;
using SportClubProject.Application.DTOs.TrainingSessionDto;
using SportClubProject.Application.Interfaces;
using SportClubProject.Infrastructure.Interfaces;
using SportClubProject.Models.Entities;

namespace SportClubProject.Application.Services
{
    public class TrainingSessionService : ITrainingSessionService
    {
        private readonly ITrainingSessionRepository _repository;
        private readonly IMapper _mapper;

        public TrainingSessionService(ITrainingSessionRepository repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public TrainingSessionResponseDto CreateTrainingSession(CreateTrainingSessionRequestDto trainingSession)
        {
            var trainingSessionEntity = _mapper.Map<TrainingSession>(trainingSession);
            return _mapper.Map<TrainingSessionResponseDto>(_repository.Create(trainingSessionEntity));
        }

        public TrainingSessionResponseDto DeleteTrainingSession(Guid Id)
        {
            return _mapper.Map<TrainingSessionResponseDto>(_repository.Delete(Id));
        }


        public TrainingSessionResponseDto GetTrainingSessionById(Guid Id)
        {
            return _mapper.Map<TrainingSessionResponseDto>(_repository.GetById(Id));
        }

        public PagingResponseDto<TrainingSessionResponseDto> ListTrainingSession(PagingParametersDto pagingParametersDto)
        {
            var result = _repository.GetList(pagingParametersDto);

            PagingResponseDto<TrainingSessionResponseDto> response = new PagingResponseDto<TrainingSessionResponseDto>()
            {
                PageSize = pagingParametersDto.PageSize,
                PageIndex = pagingParametersDto.PageIndex,
                TotalItems = result.totalItem,
                Data = _mapper.Map<List<TrainingSessionResponseDto>>(result.list)
            };

            return response;
        }

        public TrainingSessionResponseDto UpdateTrainingSession(Guid Id, UpdateTrainingSessionRequestDto trainingSession)
        {
            var TrainingSessionEntity = _mapper.Map<TrainingSession>(trainingSession);
            return _mapper.Map<TrainingSessionResponseDto>(_repository.Update(Id, TrainingSessionEntity));
        }
    }
}
