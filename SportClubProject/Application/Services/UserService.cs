using AutoMapper;
using SportClubProject.Application.DTOs;
using SportClubProject.Application.DTOs.UserDto;
using SportClubProject.Application.Interfaces;
using SportClubProject.Infrastructure.Interfaces;
using SportClubProject.Models.Entities;

namespace SportClubProject.Application.Services
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _repository;
        private readonly IMapper _mapper;

        public UserService(IUserRepository repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public UserResponseDto CreateUser(CreateUserRequestDto user)
        {
            var userEntity = _mapper.Map<User>(user);
            return _mapper.Map<UserResponseDto>(_repository.Create(userEntity));
        }

        public UserResponseDto DeleteUser(Guid Id)
        {
            return _mapper.Map<UserResponseDto>(_repository.Delete(Id));
        }


        public UserResponseDto GetUserById(Guid Id)
        {
            return _mapper.Map<UserResponseDto>(_repository.GetById(Id));
        }

        public UserResponseDto GetUserByUsername(string Username)
        {
            return _mapper.Map<UserResponseDto>(_repository.GetByUsername(Username));
        }

        public PagingResponseDto<UserResponseDto> ListUser(PagingParametersDto pagingParametersDto)
        {
            var result = _repository.GetList(pagingParametersDto);

            PagingResponseDto<UserResponseDto> response = new PagingResponseDto<UserResponseDto>()
            {
                PageSize = pagingParametersDto.PageSize,
                PageIndex = pagingParametersDto.PageIndex,
                TotalItems = result.totalItem,
                Data = _mapper.Map<List<UserResponseDto>>(result.list)
            };

            return response;
        }



        public UserResponseDto Login(string username, string password)
        {
            var userForLogin = _mapper.Map<UserResponseDto>(_repository.GetByUsername(username));
            if (userForLogin == null)
                throw new Exception("Invalid credential");
            if (userForLogin.Password != password)
                throw new Exception("Invalid credential");
            return userForLogin;
        }

        public UserResponseDto UpdateUser(Guid Id, UpdateUserRequestDto user)
        {
            var UserEntity = _mapper.Map<User>(user);
            return _mapper.Map<UserResponseDto>(_repository.Update(Id, UserEntity));
        }
    }
}
