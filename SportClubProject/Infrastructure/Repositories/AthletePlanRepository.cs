using SportClubProject.Application.DTOs;
using SportClubProject.Infrastructure.Contexts;
using SportClubProject.Infrastructure.Exceptions;
using SportClubProject.Infrastructure.Interfaces;
using SportClubProject.Models.Entities;

namespace SportClubProject.Infrastructure.Repositories
{
    public class AthletePlanRepository : IAthletePlanRepository
    {
        private readonly SportClubDbContext _context;
        public AthletePlanRepository(SportClubDbContext context)
        {
            _context = context;
        }
        public AthletePlan Create(AthletePlan athletePlan)
        {
            var createdAthletePlan = _context.Add(athletePlan).Entity;
            if (_context.SaveChanges() == 0)
                throw new RepositoryException("Error on Create AthletePlan");
            return createdAthletePlan;
        }

        public AthletePlan Delete(Guid Id)
        {
            var athletePlanForDelete = _context.AthletePlans.Where(a => a.Id == Id).FirstOrDefault();
            if (athletePlanForDelete == null)
                throw new RepositoryException("Error on Delete athletePlan");
            _context.Remove(athletePlanForDelete);
            _context.SaveChanges();
            return athletePlanForDelete;
        }

        public AthletePlan GetById(Guid Id)
        {
            var athletePlanForGet = _context.AthletePlans.Where(a => a.Id == Id).FirstOrDefault();
            if (athletePlanForGet == null)
                throw new RepositoryException("Error on Get athletePlan by Id");
            return athletePlanForGet;
        }


        public (List<AthletePlan> list, int totalItem) GetList(PagingParametersDto pagingParametersDto)
        {
            var query = _context.AthletePlans.AsQueryable();

            if (!string.IsNullOrEmpty(pagingParametersDto.SearchItem))
            {
                query = pagingParametersDto.SearchItem switch
                {
                    _ => query
                };
            }

            if (!string.IsNullOrEmpty(pagingParametersDto.SortBy))
            {
                query = pagingParametersDto.SortBy switch
                {
                    "createdate" => pagingParametersDto.Descending
                                    ? query.OrderByDescending(q => q.CreateDate)
                                    : query.OrderBy(q => q.CreateDate),
 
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


        public AthletePlan Update(Guid Id, AthletePlan athletePlan)
        {
            var athletePlanForUpdate = _context.AthletePlans.Where(a => a.Id == Id).FirstOrDefault();
            if (athletePlanForUpdate == null)
                throw new RepositoryException("Error on Get athletePlan by Id from update");
          //  athletePlanForUpdate.AthleteId = athletePlan.AthleteId;
            _context.AthletePlans.Update(athletePlanForUpdate);
            if (_context.SaveChanges() == 0)
                throw new RepositoryException("Error on updating athletePlan");
            return athletePlanForUpdate;
        }
    }
}
