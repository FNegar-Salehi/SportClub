using Microsoft.AspNetCore.Mvc;
using SportClubProject.Application.DTOs;
using SportClubProject.Application.DTOs.AthleteDto;
using SportClubProject.Application.DTOs.BookingDto;
using SportClubProject.Application.Interfaces;
using SportClubProject.Application.Services;
using SportClubProject.Models.Entities;
namespace SportClubProject.Controllers
{
    public class BookingController : Controller
    {
        private readonly IBookingService _bookingService;

        public BookingController(IBookingService bookingService)
        {
            _bookingService = bookingService;
        }

        [HttpGet]
        public IActionResult ListBooking([FromQuery] PagingParametersDto pagingParametersDto)
        {
            PagingResponseDto<BookingResponseDto> bookings = _bookingService.ListBooking(pagingParametersDto);
            return View(bookings);
        }


        [HttpGet]
        public IActionResult CreateBooking()
        {
            return View();
        }

        [HttpPost]
        public IActionResult CreateBooking(CreateBookingRequestDto booking)
        {
            _bookingService.CreateBooking(booking);
            return RedirectToAction("ListBooking");
        }


        public IActionResult UpdateBooking(Guid Id)
        {
            BookingResponseDto booking = _bookingService.GetBookingById(Id);
            return View(booking);
        }

        [HttpPost]
        public IActionResult UpdateBooking(Guid Id, UpdateBookingRequestDto booking)
        {
            BookingResponseDto currentBookingInfo = _bookingService.UpdateBooking(Id, booking);
            return RedirectToAction("ListBooking");
        }

        [HttpGet]
        public IActionResult DeleteBooking(Guid Id)
        {
            BookingResponseDto booking = _bookingService.GetBookingById(Id);
            return View(booking);
        }

        [HttpPost]
        public IActionResult DeleteBooking(Guid Id, string PhoneNumber)
        {
            _bookingService.DeleteBooking(Id);
            return RedirectToAction("ListBooking");
        }


        public IActionResult Index()
        {
            return View();
        }
    }
}