using SportClubProject.Application.DTOs;
using SportClubProject.Infrastructure.Contexts;
using SportClubProject.Infrastructure.Exceptions;
using SportClubProject.Infrastructure.Interfaces;
using SportClubProject.Models.Entities;

namespace SportClubProject.Infrastructure.Repositories
{
    public class TrainingSessionRepository : ITrainingSessionRepository
    {
        private readonly SportClubDbContext _context;
        public TrainingSessionRepository(SportClubDbContext context)
        {
            _context = context;
        }
        public TrainingSession Create(TrainingSession trainingSession)
        {
            var createdTrainingSession = _context.Add(trainingSession).Entity;
            if (_context.SaveChanges() == 0)
                throw new RepositoryException("Error on Create TrainingSession");
            return createdTrainingSession;
        }

        public TrainingSession Delete(Guid Id)
        {
            var trainingSessionForDelete = _context.TrainingSessions.Where(a => a.Id == Id).FirstOrDefault();
            if (trainingSessionForDelete == null)
                throw new RepositoryException("Error on Delete trainingSession");
            _context.Remove(trainingSessionForDelete);
            _context.SaveChanges();
            return trainingSessionForDelete;
        }

        public TrainingSession GetById(Guid Id)
        {
            var trainingSessionForGet = _context.TrainingSessions.Where(a => a.Id == Id).FirstOrDefault();
            if (trainingSessionForGet == null)
                throw new RepositoryException("Error on Get trainingSession by Id");
            return trainingSessionForGet;
        }

        public (List<TrainingSession> list, int totalItem) GetList(PagingParametersDto pagingParametersDto)
        {
            var query = _context.TrainingSessions.AsQueryable();

            if (!string.IsNullOrEmpty(pagingParametersDto.SearchItem))
            {
                query = pagingParametersDto.SearchItem.ToLower() switch
                {
                    "title" => query.Where(q => q.Title.ToLower().Contains(pagingParametersDto.SearchValue!)),
                    "capacity" => query.Where(q => q.Capacity.ToString().Contains(pagingParametersDto.SearchValue!)),
                    _ => query
                };
            }


            if (!string.IsNullOrEmpty(pagingParametersDto.SortBy))
            {
                query = pagingParametersDto.SortBy.ToLower() switch
                {
                    "title" => pagingParametersDto.Descending
                                    ? query.OrderByDescending(q => q.Title)
                                    : query.OrderBy(q => q.Title),
                    "capacity" => pagingParametersDto.Descending
                                    ? query.OrderByDescending(q => q.Capacity)
                                    : query.OrderBy(q => q.Capacity),
                    "branchid" => pagingParametersDto.Descending
                                    ? query.OrderByDescending(q => q.BranchId)
                                    : query.OrderBy(q => q.BranchId),
                    "trainerid" => pagingParametersDto.Descending
                                    ? query.OrderByDescending(q => q.TrainerId)
                                    : query.OrderBy(q => q.TrainerId),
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


        public TrainingSession Update(Guid Id, TrainingSession trainingSession)
        {
            var trainingSessionForUpdate = _context.TrainingSessions.Where(a => a.Id == Id).FirstOrDefault();
            if (trainingSessionForUpdate == null)
                throw new RepositoryException("Error on Get trainingSession by Id from update");
            trainingSessionForUpdate.Title = trainingSession.Title;
            trainingSessionForUpdate.StartTime = trainingSession.StartTime;
            trainingSessionForUpdate.EndTime = trainingSession.EndTime;
            trainingSessionForUpdate.Capacity = trainingSession.Capacity;
            _context.TrainingSessions.Update(trainingSessionForUpdate);
            if (_context.SaveChanges() == 0)
                throw new RepositoryException("Error on updating trainingSession");
            return trainingSessionForUpdate;
        }
    }
}
