using Microsoft.EntityFrameworkCore;
using VoetballersApp.Models;


namespace VoetballersApp.Data
{
    public class FootballContext : DbContext
    {
        public DbSet<Team> Teams { get; set; }
        public DbSet<Player> Players { get; set; }


        public FootballContext(DbContextOptions<FootballContext> options) : base(options)
        {
        }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Team>()
            .HasMany(t => t.Players)
            .WithOne(p => p.Team)
            .HasForeignKey(p => p.TeamId)
            .OnDelete(DeleteBehavior.Cascade);


            modelBuilder.Entity<Team>().HasData(
            new Team { TeamId = 1, Name = "FC Ajax" },
            new Team { TeamId = 2, Name = "PSV" }
            );


            modelBuilder.Entity<Player>().HasData(
            new Player { PlayerId = 1, FirstName = "Johan", LastName = "Cruijff", ShirtNumber = 14, TeamId = 1 },
            new Player { PlayerId = 2, FirstName = "Marco", LastName = "van Basten", ShirtNumber = 9, TeamId = 2 }
            );


            base.OnModelCreating(modelBuilder);
        }
    }
}