using SportClubProject.Application.DTOs;
using SportClubProject.Models.Entities;

namespace SportClubProject.Infrastructure.Interfaces
{
    public interface IBranchRepository
    {
        List<Branch> GetList();
        Branch GetById(Guid Id);
        Branch Create(Branch branch);
        Branch Update(Guid Id, Branch branch);
        Branch Delete(Guid Id);
    }
}
