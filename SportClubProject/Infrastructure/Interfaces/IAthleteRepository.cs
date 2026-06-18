using SportClubProject.Application.DTOs;
using SportClubProject.Models.Entities;

namespace SportClubProject.Infrastructure.Interfaces
{
    public interface IAthleteRepository
    {
        (List<Athlete> list,int totalItem) GetList(PagingParametersDto pagingParametersDto);
        Athlete GetById(Guid Id);
        Athlete? GetByUsername(string username);
        Athlete Create(Athlete athlete);
        Athlete Update(Guid Id,Athlete athlete);
        Athlete Delete(Guid Id);
    }
}
