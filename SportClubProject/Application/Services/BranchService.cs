using AutoMapper;
using SportClubProject.Application.DTOs;
using SportClubProject.Application.DTOs.BranchDto;
using SportClubProject.Application.Interfaces;
using SportClubProject.Infrastructure.Interfaces;
using SportClubProject.Models.Entities;

namespace SportClubProject.Application.Services
{
    public class BranchService : IBranchService
    {
        private readonly IBranchRepository _repository;
        private readonly IMapper _mapper;

        public BranchService(IBranchRepository repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public BranchResponseDto CreateBranch(CreateBranchRequestDto branch)
        {
            var branchEntity = _mapper.Map<Branch>(branch);
            return _mapper.Map<BranchResponseDto>(_repository.Create(branchEntity));
        }

        public BranchResponseDto DeleteBranch(Guid Id)
        {
            return _mapper.Map<BranchResponseDto>(_repository.Delete(Id));
        }


        public BranchResponseDto GetBranchById(Guid Id)
        {
            return _mapper.Map<BranchResponseDto>(_repository.GetById(Id));
        }

        public List<BranchResponseDto> ListBranch()
        {
            return _mapper.Map<List<BranchResponseDto>>(_repository.GetList());
        }


        public BranchResponseDto UpdateBranch(Guid Id, UpdateBranchRequestDto branch)
        {
            var BranchEntity = _mapper.Map<Branch>(branch);
            return _mapper.Map<BranchResponseDto>(_repository.Update(Id, BranchEntity));
        }
    }
}
