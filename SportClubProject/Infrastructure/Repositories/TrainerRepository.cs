using SportClubProject.Application.DTOs;
using SportClubProject.Infrastructure.Contexts;
using SportClubProject.Infrastructure.Exceptions;
using SportClubProject.Infrastructure.Interfaces;
using SportClubProject.Models.Entities;

namespace SportClubProject.Infrastructure.Repositories
{
    public class TrainerRepository : ITrainerRepository
    {
        private readonly SportClubDbContext _context;
        public TrainerRepository(SportClubDbContext context)
        {
            _context = context;
        }
        public Trainer Create(Trainer trainer)
        {
            var createdTrainer = _context.Add(trainer).Entity;
            if (_context.SaveChanges() == 0)
                throw new RepositoryException("Error on Create Trainer");
            return createdTrainer;
        }

        public Trainer Delete(Guid Id)
        {
            var trainerForDelete = _context.Trainers.Where(a => a.Id == Id).FirstOrDefault();
            if (trainerForDelete == null)
                throw new RepositoryException("Error on Delete trainer");
            _context.Remove(trainerForDelete);
            _context.SaveChanges();
            return trainerForDelete;
        }

        public Trainer GetById(Guid Id)
        {
            var trainerForGet = _context.Trainers.Where(a => a.Id == Id).FirstOrDefault();
            if (trainerForGet == null)
                throw new RepositoryException("Error on Get trainer by Id");
            return trainerForGet;
        }

        public Trainer? GetByUsername(string username) =>
            _context.Trainers.Where(a => a.UserName == username).FirstOrDefault();


        public (List<Trainer> list, int totalItem) GetList(PagingParametersDto pagingParametersDto)
        {
            var query = _context.Trainers.AsQueryable();

            if (!string.IsNullOrEmpty(pagingParametersDto.SearchItem))
            {
                query = pagingParametersDto.SearchItem.ToLower() switch
                {
                    "username" => query.Where(q => q.UserName.ToLower().Contains(pagingParametersDto.SearchValue!)),
                    "firstname" => query.Where(q => q.FirstName.ToLower().Contains(pagingParametersDto.SearchValue!)),
                    "lastname" => query.Where(q => q.LastName.ToLower().Contains(pagingParametersDto.SearchValue!)),
                    _ => query
                };
            }


            if (!string.IsNullOrEmpty(pagingParametersDto.SortBy))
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

            var result = query.ToList();

            return (result, totalCount);
        }
        public Trainer Update(Guid Id, Trainer trainer)
        {
            var trainerForUpdate = _context.Trainers.Where(a => a.Id == Id).FirstOrDefault();
            if (trainerForUpdate == null)
                throw new RepositoryException("Error on Get trainer by Id from update");
            trainerForUpdate.FirstName = trainer.FirstName;
            trainerForUpdate.LastName = trainer.LastName;
            trainerForUpdate.Password = trainer.Password;
            trainerForUpdate.PhoneNumber = trainer.PhoneNumber;
            trainerForUpdate.Speciality = trainer.Speciality;
            trainerForUpdate.UserName = trainer.UserName;
            _context.Trainers.Update(trainerForUpdate);
            if (_context.SaveChanges() == 0)
                throw new RepositoryException("Error on updating trainer");
            return trainerForUpdate;
        }
    }
}
