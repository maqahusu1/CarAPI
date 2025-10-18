namespace CarAPI.DTOs.Car
{
    public class CarDto
    {
        public class CarDto
        {
            public int Id { get; set; }
            public string Model { get; set; } = string.Empty;
            public int Year { get; set; }
            public string? Color { get; set; }
            public decimal Price { get; set; }
            public int BrandId { get; set; }
            public string BrandName { get; set; } = string.Empty;
            public string? ImagePath { get; set; }
            public DateTime CreatedAt { get; set; }
            public string? ImageUrl { get; set; }
        }

        public class CreateCarDto
        {
            public string Model { get; set; } = string.Empty;
            public int Year { get; set; }
            public string? Color { get; set; }
            public decimal Price { get; set; }
            public int BrandId { get; set; }
        }
    }
}
