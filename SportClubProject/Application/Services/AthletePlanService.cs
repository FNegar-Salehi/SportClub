using AutoMapper;
using SportClubProject.Application.DTOs;
using SportClubProject.Application.DTOs.AthletePlanDto;
using SportClubProject.Application.Interfaces;
using SportClubProject.Infrastructure.Interfaces;
using SportClubProject.Models.Entities;

namespace SportClubProject.Application.Services
{
    public class AthletePlanService : IAthletePlanService
    {
        private readonly IAthletePlanRepository _repository;
        private readonly IMapper _mapper;

        public AthletePlanService(IAthletePlanRepository repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public AthletePlanResponseDto CreateAthletePlan(CreateAthletePlanRequestDto athletePlan)
        {
            var athletePlanEntity = _mapper.Map<AthletePlan>(athletePlan);
            return _mapper.Map<AthletePlanResponseDto>(_repository.Create(athletePlanEntity));
        }

        public AthletePlanResponseDto DeleteAthletePlan(Guid Id)
        {
            return _mapper.Map<AthletePlanResponseDto>(_repository.Delete(Id));
        }


        public AthletePlanResponseDto GetAthletePlanById(Guid Id)
        {
            return _mapper.Map<AthletePlanResponseDto>(_repository.GetById(Id));
        }

        public PagingResponseDto<AthletePlanResponseDto> ListAthletePlan(PagingParametersDto pagingParametersDto)
        {
            var result = _repository.GetList(pagingParametersDto);

            PagingResponseDto<AthletePlanResponseDto> response = new PagingResponseDto<AthletePlanResponseDto>()
            {
                PageSize = pagingParametersDto.PageSize,
                PageIndex = pagingParametersDto.PageIndex,
                TotalItems = result.totalItem,
                Data = _mapper.Map<List<AthletePlanResponseDto>>(result.list)
            };

            return response;
        }

        public AthletePlanResponseDto UpdateAthletePlan(Guid Id, UpdateAthletePlanRequestDto athletePlan)
        {
            var AthletePlanEntity = _mapper.Map<AthletePlan>(athletePlan);
            return _mapper.Map<AthletePlanResponseDto>(_repository.Update(Id, AthletePlanEntity));
        }
    }
}
