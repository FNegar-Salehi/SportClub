using SportClubProject.Application.DTOs;
using SportClubProject.Models.Entities;

namespace SportClubProject.Infrastructure.Interfaces
{
    public interface IAthletePlanRepository
    {
        (List<AthletePlan> list, int totalItem) GetList(PagingParametersDto pagingParametersDto);
        AthletePlan GetById(Guid Id);
        AthletePlan Create(AthletePlan athletePlan);
        AthletePlan Update(Guid Id, AthletePlan athletePlan);
        AthletePlan Delete(Guid Id);
    }
}
