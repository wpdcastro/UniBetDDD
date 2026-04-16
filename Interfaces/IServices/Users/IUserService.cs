using UniBet.DTOs.Users;
using UniBet.DTOs.Users.Filters;
using UniBet.Entities.Users;
using UniBet.Helpers;

namespace UniBet.Interfaces.IServices.Users
{
    public interface IUserService
    {
        public List<User> ListUsers();
        public User GetById(Guid id);
        public Paginator<UserEmail> Paginate(UserFilter filter);
        public void CreateUser(CreateUserDTO user);
        public void UpdateUser(Guid id, User user);
        public void DeleteUser(Guid id);
    }
}
