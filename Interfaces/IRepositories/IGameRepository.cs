using UniBet.Entities;

namespace UniBet.Interfaces.IRepositories
{
    public interface IGameRepository
    {
        public List<Game> GetAll();
        public Game? FindById(Guid id);
        public void Create(Game game);
        public void Update(Game game);
        public void Delete(Game game);
    }
}
