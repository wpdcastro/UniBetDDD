using UniBet.Entities.Users;
using UniBet.Interfaces.IRepositories.Users;
using UniBet.ValueObjects;

namespace UniBet.UseCases.Users
{
    public class ChangeProfileUseCase
    {
        private readonly IUserRepository _userRepository;

        public ChangeProfileUseCase(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public void Run(string firstName, string lastName, string email, Guid userId)
        {
            User user = _userRepository.FindById(userId)
                ?? throw new Exception("Usuário não encontrado");

            user.ChangeProfile(firstName, lastName, new Email(email));

            _userRepository.Update(user);
        }
    }
}
