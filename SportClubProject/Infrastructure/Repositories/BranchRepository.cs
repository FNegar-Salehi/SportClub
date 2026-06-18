using SportClubProject.Application.DTOs;
using SportClubProject.Infrastructure.Contexts;
using SportClubProject.Infrastructure.Exceptions;
using SportClubProject.Infrastructure.Interfaces;
using SportClubProject.Models.Entities;

namespace SportClubProject.Infrastructure.Repositories
{
    public class BranchRepository : IBranchRepository
    {
        private readonly SportClubDbContext _context;
        public BranchRepository(SportClubDbContext context)
        {
            _context = context;
        }
        public Branch Create(Branch branch)
        {
            var createdBranch = _context.Add(branch).Entity;
            if (_context.SaveChanges() == 0)
                throw new RepositoryException("Error on Create Branch");
            return createdBranch;
        }

        public Branch Delete(Guid Id)
        {
            var branchForDelete = _context.Branches.Where(a => a.Id == Id).FirstOrDefault();
            if (branchForDelete == null)
                throw new RepositoryException("Error on Delete branch");
            _context.Remove(branchForDelete);
            _context.SaveChanges();
            return branchForDelete;
        }

        public Branch GetById(Guid Id)
        {
            var branchForGet = _context.Branches.Where(a => a.Id == Id).FirstOrDefault();
            if (branchForGet == null)
                throw new RepositoryException("Error on Get branch by Id");
            return branchForGet;
        }


        public List<Branch> GetList()
        {
            return _context.Branches.ToList();
        }

        public Branch Update(Guid Id, Branch branch)
        {
            var branchForUpdate = _context.Branches.Where(a => a.Id == Id).FirstOrDefault();
            if (branchForUpdate == null)
                throw new RepositoryException("Error on Get branch by Id from update");
            branchForUpdate.Name = branch.Name;
            branchForUpdate.Phone = branch.Phone;
            branchForUpdate.Address = branch.Address;
            _context.Branches.Update(branchForUpdate);
            if (_context.SaveChanges() == 0)
                throw new RepositoryException("Error on updating branch");
            return branchForUpdate;
        }
    }
}
