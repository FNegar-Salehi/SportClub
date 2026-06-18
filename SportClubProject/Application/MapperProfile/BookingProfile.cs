using AutoMapper;
using SportClubProject.Application.Converter;
using SportClubProject.Application.DTOs.BookingDto;
using SportClubProject.Models.Entities;

namespace SportClubProject.Application.MapperProfile
{
    public class BookingProfile : Profile
    {
        public BookingProfile()
        {
            CreateMap<CreateBookingRequestDto, Booking>();
            CreateMap<UpdateBookingRequestDto, Booking>();

            CreateMap<Booking, BookingResponseDto>().
                ForMember(s => s.BookingDate, opt =>
                {
                    opt.ConvertUsing(new GregorianToPersianConverter(), o => o.BookingDate);
                });
        }
    }
}
