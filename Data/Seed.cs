using UniBet.Entities.Games;
using UniBet.Entities.Users;
using UniBet.ValueObjects;

namespace UniBet.Data
{
    public static class Seed
    {
        public static void Run(Context context)
        {
            if (context.Users.Any() || context.Games.Any())
                return;

            // --- Usuários ---
            var user1 = new User
            {
                FirstName = "Rafael",
                LastName = "Mendonça",
                Email = new Email("rafael.mendonca@gmail.com"),
                BirthDate = new DateTime(1992, 3, 18),
            };
            user1.UpdatePassword("Raf*Teste9");

            var user2 = new User
            {
                FirstName = "Juliana",
                LastName = "Costa",
                Email = new Email("ju.costa@hotmail.com"),
                BirthDate = new DateTime(1997, 11, 5),
            };
            user2.UpdatePassword("Juli*Pass3");

            var user3 = new User
            {
                FirstName = "Diego",
                LastName = "Alves",
                Email = new Email("diegoalves@outlook.com"),
                BirthDate = new DateTime(1988, 7, 22),
            };
            user3.UpdatePassword("Diego*2024");

            context.Users.AddRange(user1, user2, user3);
            context.SaveChanges();

            // Define saldo via change tracker (Balance tem setter privado)
            context.Entry(user1).Property(u => u.Balance).CurrentValue = 1000m;
            context.Entry(user2).Property(u => u.Balance).CurrentValue = 500m;
            context.Entry(user3).Property(u => u.Balance).CurrentValue = 2000m;
            context.SaveChanges();

            // --- Jogos ---

            // Jogo 1: Pendente (ainda sem apostas)
            var game1 = new Game
            {
                Name = "Brasileirão - Rodada 10",
                Description = "Flamengo x Palmeiras",
                ImageUrl = "https://example.com/game1.jpg",
                ATeam = new Team("Flamengo"),
                BTeam = new Team("Palmeiras"),
            };

            // Jogo 2: Ativo (aceita apostas)
            var game2 = new Game
            {
                Name = "Libertadores - Quartas",
                Description = "Boca Juniors x River Plate",
                ImageUrl = "https://example.com/game2.jpg",
                ATeam = new Team("Boca Juniors"),
                BTeam = new Team("River Plate"),
            };

            // Jogo 3: Já finalizado
            var game3 = new Game
            {
                Name = "Champions League - Final",
                Description = "Real Madrid x Manchester City",
                ImageUrl = "https://example.com/game3.jpg",
                ATeam = new Team("Real Madrid"),
                BTeam = new Team("Manchester City"),
            };

            context.Games.AddRange(game1, game2, game3);
            context.SaveChanges();

            // Transições de status
            game2.Activate();
            game3.Activate();
            game3.Finish();
            context.SaveChanges();

            // --- Apostas no jogo ativo (game2) ---
            game2.Place(user1.Id, new Amount(150m), new Team("Boca Juniors"));
            game2.Place(user2.Id, new Amount(200m), new Team("River Plate"));
            context.SaveChanges();

            // Atualiza saldo dos usuários após apostas
            context.Entry(user1).Property(u => u.Balance).CurrentValue = user1.Balance;
            context.Entry(user2).Property(u => u.Balance).CurrentValue = user2.Balance;
            context.SaveChanges();
        }
    }
}
