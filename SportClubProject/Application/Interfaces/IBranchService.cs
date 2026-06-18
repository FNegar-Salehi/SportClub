using SportClubProject.Application.DTOs;
using SportClubProject.Application.DTOs.BranchDto;

namespace SportClubProject.Application.Interfaces
{
    public interface IBranchService
    {

        BranchResponseDto CreateBranch(CreateBranchRequestDto branch);
        List<BranchResponseDto> ListBranch();
        BranchResponseDto GetBranchById(Guid Id);
        BranchResponseDto UpdateBranch(Guid Id, UpdateBranchRequestDto branch);
        BranchResponseDto DeleteBranch(Guid Id);
    }
}
