using Moq;
using UniBet.Entities.Users;
using UniBet.Interfaces.IRepositories.Users;
using UniBet.UseCases.Users;
using UniBet.ValueObjects;

namespace UniBet.Tests.UseCases.Users
{
    public class ChangeProfileUseCaseTests
    {
        private readonly Mock<IUserRepository> _repoMock = new();
        private readonly ChangeProfileUseCase _useCase;

        public ChangeProfileUseCaseTests()
        {
            _useCase = new ChangeProfileUseCase(_repoMock.Object);
        }

        [Fact]
        public void Run_UsuarioExistente_DeveAtualizarEPersistir()
        {
            var userId = Guid.NewGuid();
            var user = new User { FirstName = "Velho", LastName = "Nome", Email = new Email("old@email.com") };

            _repoMock.Setup(r => r.FindById(userId)).Returns(user);

            _useCase.Run("Novo", "Nome", "novo@email.com", userId);

            Assert.Equal("Novo", user.FirstName);
            Assert.Equal("novo@email.com", user.EmailValue);
            _repoMock.Verify(r => r.Update(user), Times.Once);
        }

        [Fact]
        public void Run_UsuarioNaoEncontrado_DeveLancarExcecao()
        {
            _repoMock.Setup(r => r.FindById(It.IsAny<Guid>())).Returns((User?)null);

            Assert.Throws<Exception>(() =>
                _useCase.Run("Novo", "Nome", "novo@email.com", Guid.NewGuid()));
        }

        [Fact]
        public void Run_EmailInvalido_DeveLancarExcecao()
        {
            var userId = Guid.NewGuid();
            var user = new User { FirstName = "Velho", Email = new Email("old@email.com") };
            _repoMock.Setup(r => r.FindById(userId)).Returns(user);

            Assert.Throws<FormatException>(() =>
                _useCase.Run("Novo", "Nome", "emailinvalido", userId));

            _repoMock.Verify(r => r.Update(It.IsAny<User>()), Times.Never);
        }
    }
}
