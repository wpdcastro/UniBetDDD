using UniBet.Entities.Users;
using UniBet.ValueObjects;

namespace UniBet.Entities.Games
{
    public class Bet : EntityBase
    {
        public Guid UserId { get; private set; }
        public Guid GameId { get; private set; }

        // EF Core: persistimos os valores primitivos dos VOs
        public decimal AmountValue { get; private set; }
        public Amount Amount
        {
            get => new Amount(AmountValue);
            private set => AmountValue = value.Value;
        }

        public string TeamValue { get; private set; }
        public Team Team
        {
            get => new Team(TeamValue);
            private set => TeamValue = value.Value;
        }

        // Navegação EF Core
        public User? User { get; private set; }
        public Game? Game { get; private set; }

        protected Bet() { } // necessário para EF Core

        public Bet(Guid userId, Guid gameId, Amount amount, Team team)
        {
            this.UserId = userId;
            this.GameId = gameId;
            this.Amount = amount;
            this.Team = team;
        }
    }
}
