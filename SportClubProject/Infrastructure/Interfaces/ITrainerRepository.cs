using SportClubProject.Application.DTOs;
using SportClubProject.Models.Entities;

namespace SportClubProject.Infrastructure.Interfaces
{
    public interface ITrainerRepository
    {
        (List<Trainer> list, int totalItem) GetList(PagingParametersDto pagingParametersDto);
        Trainer GetById(Guid Id);
        Trainer? GetByUsername(string username);   
        Trainer Create(Trainer trainer);
        Trainer Update(Guid Id, Trainer trainer);
        Trainer Delete(Guid Id);

    }
}
