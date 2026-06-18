using SportClubProject.Application.DTOs;
using SportClubProject.Infrastructure.Contexts;
using SportClubProject.Infrastructure.Exceptions;
using SportClubProject.Infrastructure.Interfaces;
using SportClubProject.Models.Entities;

namespace SportClubProject.Infrastructure.Repositories
{
    public class TrainingPlanRepository : ITrainingPlanRepository
    {
        private readonly SportClubDbContext _context;
        public TrainingPlanRepository(SportClubDbContext context)
        {
            _context = context;
        }
        public TrainingPlan Create(TrainingPlan trainingPlan)
        {
            var createdTrainingPlan = _context.Add(trainingPlan).Entity;
            if (_context.SaveChanges() == 0)
                throw new RepositoryException("Error on Create TrainingPlan");
            return createdTrainingPlan;
        }

        public TrainingPlan Delete(Guid Id)
        {
            var trainingPlanForDelete = _context.TrainingPlans.Where(a => a.Id == Id).FirstOrDefault();
            if (trainingPlanForDelete == null)
                throw new RepositoryException("Error on Delete trainingPlan");
            _context.Remove(trainingPlanForDelete);
            _context.SaveChanges();
            return trainingPlanForDelete;
        }

        public TrainingPlan GetById(Guid Id)
        {
            var trainingPlanForGet = _context.TrainingPlans.Where(a => a.Id == Id).FirstOrDefault();
            if (trainingPlanForGet == null)
                throw new RepositoryException("Error on Get trainingPlan by Id");
            return trainingPlanForGet;
        }

        public (List<TrainingPlan> list, int totalItem) GetList(PagingParametersDto pagingParametersDto)
        {
            var query = _context.TrainingPlans.AsQueryable();

            if (!string.IsNullOrEmpty(pagingParametersDto.SearchItem))
            {
                query = pagingParametersDto.SearchItem.ToLower() switch
                {
                    "title" => query.Where(q => q.Title.ToLower().Contains(pagingParametersDto.SearchValue!)),
                    "level" => query.Where(q => q.Level.ToLower().Contains(pagingParametersDto.SearchValue!)),
                    "description" => query.Where(q => q.Description.ToLower().Contains(pagingParametersDto.SearchValue!)),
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
                    "level" => pagingParametersDto.Descending
                                    ? query.OrderByDescending(q => q.Level)
                                    : query.OrderBy(q => q.Level),
                    "description" => pagingParametersDto.Descending
                                    ? query.OrderByDescending(q => q.Description)
                                    : query.OrderBy(q => q.Description),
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


        public TrainingPlan Update(Guid Id, TrainingPlan trainingPlan)
        {
            var trainingPlanForUpdate = _context.TrainingPlans.Where(a => a.Id == Id).FirstOrDefault();
            if (trainingPlanForUpdate == null)
                throw new RepositoryException("Error on Get trainingPlan by Id from update");
            trainingPlanForUpdate.Title = trainingPlan.Title;
            trainingPlanForUpdate.Level = trainingPlan.Level;
            trainingPlanForUpdate.Description = trainingPlan.Description;
            _context.TrainingPlans.Update(trainingPlanForUpdate);
            if (_context.SaveChanges() == 0)
                throw new RepositoryException("Error on updating trainingPlan");
            return trainingPlanForUpdate;
        }
    }
}
