using SportClubProject.Application.DTOs;
using SportClubProject.Infrastructure.Contexts;
using SportClubProject.Infrastructure.Exceptions;
using SportClubProject.Infrastructure.Interfaces;
using SportClubProject.Models.Entities;

namespace SportClubProject.Infrastructure.Repositories
{
    public class AthleteRepository : IAthleteRepository
    {
        private readonly SportClubDbContext _context;
        public AthleteRepository(SportClubDbContext context) 
        {
            _context = context;
        }
        public Athlete Create(Athlete athlete)
        {
            var createdAthlete = _context.Add(athlete).Entity;
            if (_context.SaveChanges() == 0)
                throw new RepositoryException("Error on Create Athlete");
            return createdAthlete;
        }

        public Athlete Delete(Guid Id)
        {
            var athleteForDelete=_context.Athletes.Where(a => a.Id == Id).FirstOrDefault();
            if (athleteForDelete == null)
                throw new RepositoryException("Error on Delete athlete");
            _context.Remove(athleteForDelete);
            _context.SaveChanges();
            return athleteForDelete;
        }

        public Athlete GetById(Guid Id)
        {
            var athleteForGet = _context.Athletes.Where(a => a.Id == Id).FirstOrDefault();
            if (athleteForGet == null)
                throw new RepositoryException("Error on Get athlete by Id");
            return athleteForGet;
        }

        public Athlete? GetByUsername(string username)=>
            _context.Athletes.Where(a => a.UserName == username).FirstOrDefault();           
        

        public (List<Athlete> list, int totalItem) GetList(PagingParametersDto pagingParametersDto)
        {
            var query=_context.Athletes.AsQueryable();            

            if(!string.IsNullOrEmpty(pagingParametersDto.SearchItem))
            {
                query = pagingParametersDto.SearchItem.ToLower() switch
                {
                    "username" => query.Where(q => q.UserName.ToLower().Contains(pagingParametersDto.SearchValue!)),
                    "firstname" => query.Where(q => q.FirstName.ToLower().Contains(pagingParametersDto.SearchValue!)),
                    "lastname" => query.Where(q => q.LastName.ToLower().Contains(pagingParametersDto.SearchValue!)),
                    _ => query
                };
            }


            if(!string.IsNullOrEmpty(pagingParametersDto.SortBy))
            {
                query = pagingParametersDto.SortBy.ToLower() switch
                {
                    "username" => pagingParametersDto.Descending
                                    ? query.OrderByDescending(q => q.UserName)
                                    : query.OrderBy(q => q.UserName),
                    "firstname" => pagingParametersDto.Descending
                                    ? query.OrderByDescending(q => q.FirstName)
                                    : query.OrderBy(q => q.FirstName),
                    "lastname" => pagingParametersDto.Descending
                                    ? query.OrderByDescending(q => q.LastName)
                                    : query.OrderBy(q => q.LastName),
                    _ => query
                };
            }

            int totalCount = query.Count();

            query = query
                .Skip((pagingParametersDto.PageIndex - 1) * pagingParametersDto.PageSize)
                .Take(pagingParametersDto.PageSize);

            var result=query.ToList();

            return (result,totalCount);
        }

        public Athlete Update(Guid Id, Athlete athlete)
        {
            var athleteForUpdate = _context.Athletes.Where(a => a.Id == Id).FirstOrDefault();
            if (athleteForUpdate == null)
                throw new RepositoryException("Error on Get athlete by Id from update");
            athleteForUpdate.FirstName=athlete.FirstName;
            athleteForUpdate.Gender=athlete.Gender;
            athleteForUpdate.LastName=athlete.LastName;
            athleteForUpdate.Password=athlete.Password;
            athleteForUpdate.PhoneNumber=athlete.PhoneNumber;
            athleteForUpdate.UserName=athlete.UserName;
            _context.Athletes.Update(athleteForUpdate);
            if(_context.SaveChanges()==0)
                throw new RepositoryException("Error on updating athlete");
            return athleteForUpdate;
        }
    }
}
