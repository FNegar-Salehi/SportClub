using SportClubProject.Application.DTOs;
using SportClubProject.Models.Entities;

namespace SportClubProject.Infrastructure.Interfaces
{
    public interface IBookingRepository
    {
        (List<Booking> list, int totalItem) GetList(PagingParametersDto pagingParametersDto);
        Booking GetById(Guid Id);
        Booking Create(Booking booking);
        Booking Update(Guid Id, Booking booking);
        Booking Delete(Guid Id);
    }
}
