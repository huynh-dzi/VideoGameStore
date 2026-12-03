using System.ComponentModel.DataAnnotations;

namespace VideoGameStore.Data
{
    public class Game
    {
        public int Id { get; set; }
        [Required]
        public string? Title { get; set; }
        [Required]
        public string? Description { get; set; }
        [Required]
        public int? YearReleased { get; set; }
        [Required]
        public decimal Price { get; set; }
        [Required]
        public int PlatformId { get; set; }
        public Platform? Platform { get; set; }
    }
}
