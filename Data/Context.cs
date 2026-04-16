using Microsoft.EntityFrameworkCore;
using UniBet.Entities.Games;
using UniBet.Entities.Users;

namespace UniBet.Data
{
    public class Context : DbContext
    {
        public Context(DbContextOptions options) : base(options) { }

        public DbSet<User> Users { get; set; }
        public DbSet<Game> Games { get; set; }
        public DbSet<Bet> Bets { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<User>(e =>
            {
                e.HasKey(u => u.Id);
                // Email VO: persiste só o valor string
                e.Property(u => u.EmailValue).HasColumnName("Email").IsRequired();
                e.Ignore(u => u.Email);
            });

            modelBuilder.Entity<Game>(e =>
            {
                e.HasKey(g => g.Id);
                e.Property(g => g.Status).HasConversion<string>();
                // Team VOs: persistimos as strings
                e.Property(g => g.ATeamValue).HasColumnName("ATeam").IsRequired();
                e.Property(g => g.BTeamValue).HasColumnName("BTeam").IsRequired();
                e.Ignore(g => g.ATeam);
                e.Ignore(g => g.BTeam);
                // Bets são carregadas via navegação
                e.HasMany(g => g.Bets)
                    .WithOne(b => b.Game)
                    .HasForeignKey(b => b.GameId);
            });

            modelBuilder.Entity<Bet>(e =>
            {
                e.HasKey(b => b.Id);
                e.Property(b => b.AmountValue).HasColumnName("Amount").IsRequired();
                e.Property(b => b.TeamValue).HasColumnName("Team").IsRequired();
                e.Ignore(b => b.Amount);
                e.Ignore(b => b.Team);
                e.HasOne(b => b.User)
                    .WithMany()
                    .HasForeignKey(b => b.UserId);
            });

            base.OnModelCreating(modelBuilder);
        }
    }
}
