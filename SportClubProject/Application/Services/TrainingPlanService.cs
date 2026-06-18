using AutoMapper;
using SportClubProject.Application.DTOs;
using SportClubProject.Application.DTOs.TrainingPlanDto;
using SportClubProject.Application.Interfaces;
using SportClubProject.Infrastructure.Interfaces;
using SportClubProject.Models.Entities;

namespace SportClubProject.Application.Services
{
    public class TrainingPlanService : ITrainingPlanService
    {
        private readonly ITrainingPlanRepository _repository;
        private readonly IMapper _mapper;

        public TrainingPlanService(ITrainingPlanRepository repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public TrainingPlanResponseDto CreateTrainingPlan(CreateTrainingPlanRequestDto trainingPlan)
        {
            var trainingPlanEntity = _mapper.Map<TrainingPlan>(trainingPlan);
            return _mapper.Map<TrainingPlanResponseDto>(_repository.Create(trainingPlanEntity));
        }

        public TrainingPlanResponseDto DeleteTrainingPlan(Guid Id)
        {
            return _mapper.Map<TrainingPlanResponseDto>(_repository.Delete(Id));
        }


        public TrainingPlanResponseDto GetTrainingPlanById(Guid Id)
        {
            return _mapper.Map<TrainingPlanResponseDto>(_repository.GetById(Id));
        }

        public PagingResponseDto<TrainingPlanResponseDto> ListTrainingPlan(PagingParametersDto pagingParametersDto)
        {
            var result = _repository.GetList(pagingParametersDto);

            PagingResponseDto<TrainingPlanResponseDto> response = new PagingResponseDto<TrainingPlanResponseDto>()
            {
                PageSize = pagingParametersDto.PageSize,
                PageIndex = pagingParametersDto.PageIndex,
                TotalItems = result.totalItem,
                Data = _mapper.Map<List<TrainingPlanResponseDto>>(result.list)
            };

            return response;
        }

        public TrainingPlanResponseDto UpdateTrainingPlan(Guid Id, UpdateTrainingPlanRequestDto trainingPlan)
        {
            var TrainingPlanEntity = _mapper.Map<TrainingPlan>(trainingPlan);
            return _mapper.Map<TrainingPlanResponseDto>(_repository.Update(Id, TrainingPlanEntity));
        }
    }
}
