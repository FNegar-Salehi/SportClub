using SportClubProject.Application.DTOs;
using SportClubProject.Infrastructure.Contexts;
using SportClubProject.Infrastructure.Exceptions;
using SportClubProject.Infrastructure.Interfaces;
using SportClubProject.Models.Entities;

namespace SportClubProject.Infrastructure.Repositories
{
    public class BookingRepository : IBookingRepository
    {
        private readonly SportClubDbContext _context;
        public BookingRepository(SportClubDbContext context)
        {
            _context = context;
        }
        public Booking Create(Booking booking)
        {
            var createdBooking = _context.Add(booking).Entity;
            if (_context.SaveChanges() == 0)
                throw new RepositoryException("Error on Create Booking");
            return createdBooking;
        }

        public Booking Delete(Guid Id)
        {
            var bookingForDelete = _context.Bookings.Where(a => a.Id == Id).FirstOrDefault();
            if (bookingForDelete == null)
                throw new RepositoryException("Error on Delete booking");
            _context.Remove(bookingForDelete);
            _context.SaveChanges();
            return bookingForDelete;
        }

        public Booking GetById(Guid Id)
        {
            var bookingForGet = _context.Bookings.Where(a => a.Id == Id).FirstOrDefault();
            if (bookingForGet == null)
                throw new RepositoryException("Error on Get booking by Id");
            return bookingForGet;
        }


        public (List<Booking> list, int totalItem) GetList(PagingParametersDto pagingParametersDto)
        {
            var query = _context.Bookings.AsQueryable();

            //if (!string.IsNullOrEmpty(pagingParametersDto.SearchItem))
            //{
            //    query = pagingParametersDto.SearchItem switch
            //    {
            //        "bookingdate" => query.Where(q => q.BookingDate.ToString("yyyy/MM/dd").Contains(pagingParametersDto.SearchValue!)),
            //        _ => query
            //    };
            //}

            if (!string.IsNullOrEmpty(pagingParametersDto.SortBy))
            {
                query = pagingParametersDto.SortBy switch
                {
                    "bookingdate" => pagingParametersDto.Descending
                                    ? query.OrderByDescending(q => q.BookingDate)
                                    : query.OrderBy(q => q.BookingDate),
                    "athleteid" => pagingParametersDto.Descending
                                    ? query.OrderByDescending(q => q.AthleteId)
                                    : query.OrderBy(q => q.AthleteId),
                    "trainingsessionid" => pagingParametersDto.Descending
                                    ? query.OrderByDescending(q => q.TrainingSessionId)
                                    : query.OrderBy(q => q.TrainingSessionId),
                           
                    _ => query
                };
            }

            int totalCount = query.Count();

            query = query
                .Skip((pagingParametersDto.PageIndex - 1) * pagingParametersDto.PageSize)
                .Take(pagingParametersDto.PageSize);

            var result = query.ToList();

            return (result, totalCount);
        }


        public Booking Update(Guid Id, Booking booking)
        {
            var bookingForUpdate = _context.Bookings.Where(a => a.Id == Id).FirstOrDefault();
            if (bookingForUpdate == null)
                throw new RepositoryException("Error on Get booking by Id from update");
            bookingForUpdate.AthleteId = booking.AthleteId;
            bookingForUpdate.TrainingSessionId = booking.TrainingSessionId;
           // bookingForUpdate.Id = booking.Id;
            bookingForUpdate.BookingDate = booking.BookingDate;
            _context.Bookings.Update(bookingForUpdate);
            if (_context.SaveChanges() == 0)
                throw new RepositoryException("Error on updating booking");
            return bookingForUpdate;
        }
    }
}
