using UniBet.DTOs.Users.Filters;
using UniBet.Entities.Users;
using UniBet.Helpers;

namespace UniBet.Interfaces.IRepositories.Users
{
    public interface IUserRepository
    {
        public List<User> GetAll();
        public Paginator<User> PaginateAll(UserFilter filter);
        public User? FindById(Guid id);
        public void Create(User user);
        public void Update(User user);
        public void Delete(User user);
    }
}
