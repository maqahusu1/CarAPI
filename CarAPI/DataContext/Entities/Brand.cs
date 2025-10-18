using Microsoft.EntityFrameworkCore;

namespace CarAPI.DataContext.Entities
{
    public class Brand
    {
        public int Id { get; set; }

        [MaxLength(100)]
        public required string Name { get; set; } = null!;

        [MaxLength(100)]
        public string? Country { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public List<Car> Cars { get; set; } = [];
    }
}
