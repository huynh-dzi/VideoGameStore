using Microsoft.EntityFrameworkCore;

namespace VideoGameStore.Data
{
    public class GameContext : DbContext
    {
        public GameContext(DbContextOptions options) : base(options)
        {
        }

        public DbSet<Game> Games { get; set; }
        public DbSet<Platform> Platforms { get; set; }

        protected override void OnModelCreating(
            ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Platform>().HasData(
                new Platform { PlatformId = 1, Name = "PlayStation" },
                new Platform { PlatformId = 2, Name = "Xbox" },
                new Platform { PlatformId = 3, Name = "Nintendo" }
            );

            modelBuilder.Entity<Game>().HasData(
                new Game
                {
                    Id = 1,
                    Title = "Elden Ring",
                    Description = "A dark fantasy action role-playing game",
                    YearReleased = 2022,
                    Price = 59.99m,
                    PlatformId = 1
                },
                new Game
                {
                    Id = 2,
                    Title = "Forza Horizon 5",
                    Description = "An open-world racing game",
                    YearReleased = 2021,
                    Price = 59.99m,
                    PlatformId = 2  
                },
                new Game
                {
                    Id = 3,
                    Title = "The Legend of Zelda: Ocarina of Time Remake",
                    Description = "A remastered version of the classic action-adventure game",
                    YearReleased = 2026,
                    Price = 69.99m,
                    PlatformId = 3
                },
                new Game
                {
                    Id = 4,
                    Title = "Mario Kart World",
                    Description = "A chaotic kart racer game with expanded tracks and vehicles",
                    YearReleased = 2025,
                    Price = 79.99m,
                    PlatformId = 3
                },
                new Game
                {
                    Id = 5,
                    Title = "Donkey Kong Bananza",
                    Description = "A platformer game about Donkey Kong recovering stolen bananas",
                    YearReleased = 2021,
                    Price = 69.99m,
                    PlatformId = 3
                },
                new Game
                {
                    Id = 6,
                    Title = "Grand Theft Auto VI",
                    Description = "An open-world game about crime set in the state of Leonida of Vice City",
                    YearReleased = 2026,
                    Price = 99.99m,
                    PlatformId = 1
                },
                new Game
                {
                    Id = 7,
                    Title = "Red Dead Redemption 2",
                    Description = "A western-themed action-adventure game",
                    YearReleased = 2018,
                    Price = 59.99m,
                    PlatformId = 1
                },
                new Game
                {
                    Id = 8,
                    Title = "Call of Duty: Modern Warfare 4",
                    Description = "A tactical military first-person shooter game",
                    YearReleased = 2026,
                    Price = 69.99m,
                    PlatformId = 2
                },
                new Game
                {
                    Id = 9,
                    Title = "Minecraft",
                    Description = "A sandbox game about building and exploring virtual worlds",
                    YearReleased = 2011,
                    Price = 19.99m,
                    PlatformId = 2
                }
            );
        }
    }
}
