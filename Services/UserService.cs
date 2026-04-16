using UniBet.DTOs;
using UniBet.DTOs.Filters;
using UniBet.Entities;
using UniBet.Helpers;
using UniBet.Interfaces.IRepositories;
using UniBet.Interfaces.IServices;
using UniBet.ValueObjects;

namespace UniBet.Services
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _repository;

        public UserService(IUserRepository repository)
        {
            _repository = repository;
        }

        public void CreateUser(CreateUserDTO dto)
        {
            User newUser = new User();
            newUser.FirstName = dto.FirstName ?? throw new Exception("FirstName é obrigatório");
            newUser.LastName = dto.LastName;
            newUser.Email = new Email(dto.Email);
            newUser.BirthDate = dto.BirthDate;

            _repository.Create(newUser);
        }

        public void DeleteUser(Guid id)
        {
            User user = _repository.FindById(id) ?? throw new Exception("Usuário não encontrado");
            _repository.Delete(user);
        }

        public User GetById(Guid id)
        {
            return _repository.FindById(id) ?? throw new Exception("Usuário não encontrado");
        }

        public Paginator<UserEmail> Paginate(UserFilter filter)
        {
            filter.Page = filter.Page <= 0 ? 1 : filter.Page;
            filter.ItensPerPage = filter.ItensPerPage <= 0 ? 10 : filter.ItensPerPage;

            Paginator<User> paginator = _repository.PaginateAll(filter);

            var emails = paginator.Data.Select(u => new UserEmail
            {
                Name = $"{u.FirstName} {u.LastName}",
                Email = u.EmailValue
            }).ToList();

            return new Paginator<UserEmail>(
                paginator.TotalPages,
                paginator.TotalItems,
                emails,
                paginator.PageCount
            );
        }

        public List<User> ListUsers()
        {
            return _repository.GetAll();
        }

        public void UpdateUser(Guid id, User user)
        {
            User existing = _repository.FindById(id) ?? throw new Exception("Usuário não encontrado");
            existing.FirstName = user.FirstName;
            existing.LastName = user.LastName;
            _repository.Update(existing);
        }
    }
}

public class UserEmail
{
    public string Email { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
}
