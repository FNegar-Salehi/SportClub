using SportClubProject.Application.DTOs;
using SportClubProject.Application.DTOs.BookingDto;
using SportClubProject.Application.DTOs.TrainerDto;
using SportClubProject.Models.Entities;

namespace SportClubProject.Application.Interfaces
{
    public interface IBookingService
    {
        BookingResponseDto CreateBooking(CreateBookingRequestDto booking);
        PagingResponseDto<BookingResponseDto> ListBooking(PagingParametersDto pagingParametersDto);
        BookingResponseDto GetBookingById(Guid Id);
        BookingResponseDto UpdateBooking(Guid Id, UpdateBookingRequestDto booking);
        BookingResponseDto DeleteBooking(Guid Id);
    }
}
