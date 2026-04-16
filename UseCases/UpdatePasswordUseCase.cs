using UniBet.Entities;
using UniBet.Interfaces.IRepositories;

namespace UniBet.UseCases
{
    public class UpdatePasswordUseCase
    {
        private readonly IUserRepository _userRepository;

        public UpdatePasswordUseCase(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public void Run(string newPassword, Guid userId)
        {
            User user = _userRepository.FindById(userId)
                ?? throw new Exception("Usuário não encontrado");

            user.UpdatePassword(newPassword);

            _userRepository.Update(user);
        }
    }
}
