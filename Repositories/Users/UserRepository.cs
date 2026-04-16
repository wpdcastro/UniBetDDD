using UniBet.Data;
using UniBet.DTOs.Users.Filters;
using UniBet.Entities.Users;
using UniBet.Helpers;
using UniBet.Interfaces.IRepositories.Users;

namespace UniBet.Repositories.Users
{
    public class UserRepository : IUserRepository
    {
        private readonly Context _database;

        public UserRepository(Context context)
        {
            _database = context;
        }

        public void Create(User user)
        {
            _database.Users.Add(user);
            _database.SaveChanges();
        }

        public void Delete(User user)
        {
            user.RemovedAt = DateTime.UtcNow; // soft delete
            _database.Users.Update(user);
            _database.SaveChanges();
        }

        public List<User> GetAll()
        {
            return _database.Users
                .Where(u => u.RemovedAt == null)
                .ToList();
        }

        public Paginator<User> PaginateAll(UserFilter filter)
        {
            var query = _database.Users
                .Where(u => u.RemovedAt == null);

            if (!string.IsNullOrEmpty(filter.Name))
                query = query.Where(u => u.FirstName.Contains(filter.Name));

            int totalItems = query.Count();
            int totalPages = (int)Math.Ceiling((decimal)totalItems / filter.ItensPerPage);

            List<User> data = query
                .Skip((filter.Page - 1) * filter.ItensPerPage)
                .Take(filter.ItensPerPage)
                .ToList();

            return new Paginator<User>(totalPages, totalItems, data, filter.ItensPerPage);
        }

        public User? FindById(Guid id)
        {
            return _database.Users.FirstOrDefault(u => u.Id == id);
        }

        public void Update(User user)
        {
            _database.Users.Update(user);
            _database.SaveChanges();
        }
    }
}
