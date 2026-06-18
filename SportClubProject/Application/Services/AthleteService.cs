using AutoMapper;
using SportClubProject.Application.DTOs;
using SportClubProject.Application.DTOs.AthleteDto;
using SportClubProject.Application.Interfaces;
using SportClubProject.Infrastructure.Interfaces;
using SportClubProject.Models.Entities;

namespace SportClubProject.Application.Services
{
    public class AthleteService : IAthleteService
    {
        private readonly IAthleteRepository _repository;
        private readonly IMapper _mapper;

        public AthleteService(IAthleteRepository repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public AthleteResponseDto CreateAthlete(CreateAthleteRequestDto athlete)
        {
            var athleteEntity = _mapper.Map<Athlete>(athlete);
            return _mapper.Map<AthleteResponseDto>(_repository.Create(athleteEntity));
        }

        public AthleteResponseDto DeleteAthlete(Guid Id)
        {
            return _mapper.Map<AthleteResponseDto>(_repository.Delete(Id));
        }


        public AthleteResponseDto GetAthleteById(Guid Id)
        {
            return _mapper.Map<AthleteResponseDto>(_repository.GetById(Id));
        }

        public AthleteResponseDto GetAthleteByUsername(string Username)
        {
            return _mapper.Map<AthleteResponseDto>(_repository.GetByUsername(Username));
        }

        public PagingResponseDto<AthleteResponseDto> ListAthlete(PagingParametersDto pagingParametersDto)
        {
            var result = _repository.GetList(pagingParametersDto);

            PagingResponseDto<AthleteResponseDto> response = new PagingResponseDto<AthleteResponseDto>()
            {
                PageSize = pagingParametersDto.PageSize,
                PageIndex = pagingParametersDto.PageIndex,
                TotalItems=result.totalItem,
                Data = _mapper.Map<List<AthleteResponseDto>>(result.list)
            };

            return response;
        }


        public AthleteResponseDto Login(string username, string password)
        {
            var athleteForLogin = _mapper.Map<AthleteResponseDto>(_repository.GetByUsername(username));
            if (athleteForLogin == null)
                throw new Exception("Invalid credential");
            if (athleteForLogin.Password != password)
                throw new Exception("Invalid credential");
            return athleteForLogin;
        }

        public AthleteResponseDto UpdateAthlete(Guid Id, UpdateAthleteRequestDto athlete)
        {
            var AthleteEntity = _mapper.Map<Athlete>(athlete);
            return _mapper.Map<AthleteResponseDto>(_repository.Update(Id, AthleteEntity));
        }
    }
}
