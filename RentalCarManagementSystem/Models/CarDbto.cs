using System;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace RentalcarManagementSystem.Models
{
    public class CarDbto
    {
        public int Id { get; set; }

        [Required, MaxLength(100)]
        public string Name { get; set; } = "";

        [Required, MaxLength(100)]
        public string Brand { get; set; } = "";

        [Required, MaxLength(100)]
        public string Category { get; set; } = "";

        [Required]
        public decimal Price { get; set; }

        public string Description { get; set; } = "";

        public string? ImageFileName { get; set; }

        public IFormFile? ImageFile { get; set; }

        [Required]
        public CarSign Status { get; set; } = CarSign.Available;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
