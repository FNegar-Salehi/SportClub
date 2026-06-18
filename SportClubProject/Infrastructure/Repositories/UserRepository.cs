using Microsoft.EntityFrameworkCore;
using SportClubProject.Application.DTOs;
using SportClubProject.Infrastructure.Contexts;
using SportClubProject.Infrastructure.Exceptions;
using SportClubProject.Infrastructure.Interfaces;
using SportClubProject.Models.Entities;

namespace SportClubProject.Infrastructure.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly SportClubDbContext _context;
        public UserRepository(SportClubDbContext context)
        {
            _context = context;
        }
        public User Create(User user)
        {
            var createdUser = _context.Add(user).Entity;
            if (_context.SaveChanges() == 0)
                throw new RepositoryException("Error on Create User");
            return createdUser;
        }

        public User Delete(Guid Id)
        {
            var userForDelete = _context.Users.Where(a => a.Id == Id).FirstOrDefault();
            if (userForDelete == null)
                throw new RepositoryException("Error on Delete user");
            _context.Remove(userForDelete);
            _context.SaveChanges();
            return userForDelete;
        }

        public User GetById(Guid Id)
        {
            var userForGet = _context.Users.Where(a => a.Id == Id).Include(u => u.Branch).FirstOrDefault();
            if (userForGet == null)
                throw new RepositoryException("Error on Get user by Id");
            return userForGet;
        }

        public User? GetByUsername(string username) =>
            _context.Users.Where(a => a.UserName == username).FirstOrDefault();


        public (List<User> list, int totalItem) GetList(PagingParametersDto pagingParametersDto)
        {
            var query = _context.Users.AsQueryable();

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

            var result = query.Include(u => u.Branch).ToList();

            return (result, totalCount);
        }


        public User Update(Guid Id, User user)
        {
            var userForUpdate = _context.Users.Where(a => a.Id == Id).FirstOrDefault();
            if (userForUpdate == null)
                throw new RepositoryException("Error on Get user by Id from update");
            userForUpdate.FirstName = user.FirstName;
            userForUpdate.Gender = user.Gender;
            userForUpdate.LastName = user.LastName;
            userForUpdate.Password = user.Password;
            userForUpdate.PhoneNumber = user.PhoneNumber;
            userForUpdate.UserName = user.UserName;
            userForUpdate.Role = user.Role;
            _context.Users.Update(userForUpdate);
            if (_context.SaveChanges() == 0)
                throw new RepositoryException("Error on updating user");
            return userForUpdate;
        }
    }
}

