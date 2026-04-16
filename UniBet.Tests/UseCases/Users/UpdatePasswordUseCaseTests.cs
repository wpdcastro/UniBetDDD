using Moq;
using UniBet.Entities.Users;
using UniBet.Interfaces.IRepositories.Users;
using UniBet.UseCases.Users;
using UniBet.ValueObjects;

namespace UniBet.Tests.UseCases.Users
{
    public class UpdatePasswordUseCaseTests
    {
        private readonly Mock<IUserRepository> _repoMock = new();
        private readonly UpdatePasswordUseCase _useCase;

        public UpdatePasswordUseCaseTests()
        {
            _useCase = new UpdatePasswordUseCase(_repoMock.Object);
        }

        [Fact]
        public void Run_SenhaValida_DeveAtualizarEPersistir()
        {
            var userId = Guid.NewGuid();
            var user = new User { Email = new Email("teste@email.com") };
            _repoMock.Setup(r => r.FindById(userId)).Returns(user);

            _useCase.Run("Nova*Senha1", userId);

            _repoMock.Verify(r => r.Update(user), Times.Once);
        }

        [Fact]
        public void Run_UsuarioNaoEncontrado_DeveLancarExcecao()
        {
            _repoMock.Setup(r => r.FindById(It.IsAny<Guid>())).Returns((User?)null);

            Assert.Throws<Exception>(() => _useCase.Run("Nova*Senha1", Guid.NewGuid()));
        }

        [Fact]
        public void Run_SenhaInvalida_NaoDevePersistir()
        {
            var userId = Guid.NewGuid();
            var user = new User { Email = new Email("teste@email.com") };
            _repoMock.Setup(r => r.FindById(userId)).Returns(user);

            Assert.Throws<ArgumentException>(() => _useCase.Run("senhafraca", userId));
            _repoMock.Verify(r => r.Update(It.IsAny<User>()), Times.Never);
        }
    }
}
