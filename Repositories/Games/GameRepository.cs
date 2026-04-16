using Microsoft.EntityFrameworkCore;
using UniBet.Data;
using UniBet.Entities.Games;
using UniBet.Interfaces.IRepositories.Games;

namespace UniBet.Repositories.Games
{
    public class GameRepository : IGameRepository
    {
        private readonly Context _database;

        public GameRepository(Context context)
        {
            _database = context;
        }

        public List<Game> GetAll()
        {
            return _database.Games
                .Include(g => g.Bets)
                .Where(g => g.RemovedAt == null)
                .ToList();
        }

        public Game? FindById(Guid id)
        {
            return _database.Games
                .Include(g => g.Bets)
                .FirstOrDefault(g => g.Id == id);
        }

        public void Create(Game game)
        {
            _database.Games.Add(game);
            _database.SaveChanges();
        }

        public void Update(Game game)
        {
            _database.Games.Update(game);
            _database.SaveChanges();
        }

        public void Delete(Game game)
        {
            game.RemovedAt = DateTime.UtcNow;
            _database.Games.Update(game);
            _database.SaveChanges();
        }
    }
}
