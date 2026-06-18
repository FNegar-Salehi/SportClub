using SportClubProject.Application.DTOs;
using SportClubProject.Models.Entities;

namespace SportClubProject.Infrastructure.Interfaces
{
    public interface IUserRepository
    {
        (List<User> list, int totalItem) GetList(PagingParametersDto pagingParametersDto);
        User GetById(Guid Id);
        User? GetByUsername(string username);
        User Create(User user);
        User Update(Guid Id, User user);
        User Delete(Guid Id);
    }
}
