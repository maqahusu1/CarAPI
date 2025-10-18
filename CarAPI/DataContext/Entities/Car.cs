using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;




namespace CarAPI.DataContext.Entities
{
    public class Car 
    {
        public int Id { get; set; }

        [MaxLength(100)]
        public required string Model { get; set; } = null!;

        public required int Year { get; set; }

        public string? Color { get; set; }

        [Precision(18, 2)]
        public required decimal Price { get; set; }

        public string? ImagePath { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        //Navigation

        public int BrandId { get; set; }
        public Brand? Brand { get; set; }
    }
}
