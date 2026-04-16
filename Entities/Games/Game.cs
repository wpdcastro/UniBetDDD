using UniBet.ValueObjects;

namespace UniBet.Entities.Games
{
    public enum GameStatus
    {
        Pending,
        Active,
        Finished,
        Cancelled
    }

    public class Game : EntityBase
    {
        public string Description { get; set; }
        public string Name { get; set; }
        public string ImageUrl { get; set; }
        public GameStatus Status { get; private set; } = GameStatus.Pending;

        private readonly List<Bet> _bets = new List<Bet>();
        public IReadOnlyCollection<Bet> Bets => _bets.AsReadOnly();

        public string ATeamValue { get; private set; }
        public string BTeamValue { get; private set; }

        public Team ATeam
        {
            get => new Team(ATeamValue);
            set => ATeamValue = value.Value;
        }

        public Team BTeam
        {
            get => new Team(BTeamValue);
            set => BTeamValue = value.Value;
        }

        public Game() { }

        public void Place(Guid userId, Amount amount, Team team)
        {
            if (Status != GameStatus.Active)
                throw new InvalidOperationException("Apostas só podem ser feitas em jogos com status Ativo");

            if (team.Value != ATeam.Value && team.Value != BTeam.Value)
                throw new Exception("Time inválido");

            _bets.Add(new Bet(userId, this.Id, amount, team));
        }

        public void Activate()
        {
            if (Status != GameStatus.Pending)
                throw new InvalidOperationException("Apenas jogos Pendentes podem ser ativados");

            Status = GameStatus.Active;
        }

        public void Finish()
        {
            if (Status != GameStatus.Active)
                throw new InvalidOperationException("Apenas jogos Ativos podem ser finalizados");

            Status = GameStatus.Finished;
        }

        public void Cancel()
        {
            if (Status == GameStatus.Finished)
                throw new InvalidOperationException("Jogos finalizados não podem ser cancelados");

            Status = GameStatus.Cancelled;
        }
    }
}
