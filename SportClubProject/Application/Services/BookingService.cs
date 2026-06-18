using AutoMapper;
using SportClubProject.Application.DTOs;
using SportClubProject.Application.DTOs.BookingDto;
using SportClubProject.Application.Interfaces;
using SportClubProject.Infrastructure.Interfaces;
using SportClubProject.Models.Entities;

namespace SportClubProject.Application.Services
{
    public class BookingService : IBookingService
    {
        private readonly IBookingRepository _repository;
        private readonly IMapper _mapper;

        public BookingService(IBookingRepository repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public BookingResponseDto CreateBooking(CreateBookingRequestDto booking)
        {
            var bookingEntity = _mapper.Map<Booking>(booking);
            return _mapper.Map<BookingResponseDto>(_repository.Create(bookingEntity));
        }

        public BookingResponseDto DeleteBooking(Guid Id)
        {
            return _mapper.Map<BookingResponseDto>(_repository.Delete(Id));
        }


        public BookingResponseDto GetBookingById(Guid Id)
        {
            return _mapper.Map<BookingResponseDto>(_repository.GetById(Id));
        }

        public PagingResponseDto<BookingResponseDto> ListBooking(PagingParametersDto pagingParametersDto)
        {
            var result = _repository.GetList(pagingParametersDto);

            PagingResponseDto<BookingResponseDto> response = new PagingResponseDto<BookingResponseDto>()
            {
                PageSize = pagingParametersDto.PageSize,
                PageIndex = pagingParametersDto.PageIndex,
                TotalItems = result.totalItem,
                Data = _mapper.Map<List<BookingResponseDto>>(result.list)
            };

            return response;
        }


        public BookingResponseDto UpdateBooking(Guid Id, UpdateBookingRequestDto booking)
        {
            var BookingEntity = _mapper.Map<Booking>(booking);
            return _mapper.Map<BookingResponseDto>(_repository.Update(Id, BookingEntity));
        }
    }
}
