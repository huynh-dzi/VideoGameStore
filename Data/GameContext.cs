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
                new Platform { PlatformId = 3, Name = "Nintendo Switch" }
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
                }   
            );
        }
    }
}
