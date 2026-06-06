using System;
using System.ComponentModel.DataAnnotations;

namespace AzureCinemaHub.Models
{
    public class Movie
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Назва фільму є обов'язковою")]
        public string Title { get; set; } = string.Empty;

        public string? Description { get; set; }

        [Required]
        public string BlobFileName { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}