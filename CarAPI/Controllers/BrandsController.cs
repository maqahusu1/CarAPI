namespace CarAPI.Controllers
{
    
    
        [ApiController]
        [Route("api/[controller]")]
        public class BrandsController : ControllerBase
        {
            private readonly ApplicationDbContext _context;

            public BrandsController(ApplicationDbContext context)
            {
                _context = context;
            }

            // GET: api/brands
            [HttpGet]
            public async Task<ActionResult<IEnumerable<BrandDto>>> GetBrands()
            {
                try
                {
                    var brands = await _context.Brands
                        .Include(b => b.Cars)
                        .Select(b => new BrandDto
                        {
                            Id = b.Id,
                            Name = b.Name,
                            Country = b.Country,
                            CreatedAt = b.CreatedAt,
                            CarCount = b.Cars.Count
                        })
                        .ToListAsync();

                    return Ok(brands);
                }
                catch (Exception ex)
                {
                    return StatusCode(500, $"Internal server error: {ex.Message}");
                }
            }

            // GET: api/brands/5
            [HttpGet("{id}")]
            public async Task<ActionResult<BrandDto>> GetBrand(int id)
            {
                try
                {
                    var brand = await _context.Brands
                        .Include(b => b.Cars)
                        .FirstOrDefaultAsync(b => b.Id == id);

                    if (brand == null)
                    {
                        return NotFound($"Brand with ID {id} not found");
                    }

                    var brandDto = new BrandDto
                    {
                        Id = brand.Id,
                        Name = brand.Name,
                        Country = brand.Country,
                        CreatedAt = brand.CreatedAt,
                        CarCount = brand.Cars.Count
                    };

                    return Ok(brandDto);
                }
                catch (Exception ex)
                {
                    return StatusCode(500, $"Internal server error: {ex.Message}");
                }
            }

            // POST: api/brands
            [HttpPost]
            public async Task<ActionResult<BrandDto>> CreateBrand(CreateBrandDto createBrandDto)
            {
                try
                {
                    if (string.IsNullOrWhiteSpace(createBrandDto.Name))
                    {
                        return BadRequest("Brand name is required");
                    }

                    // Check if brand already exists
                    var existingBrand = await _context.Brands
                        .FirstOrDefaultAsync(b => b.Name.ToLower() == createBrandDto.Name.ToLower());

                    if (existingBrand != null)
                    {
                        return Conflict($"Brand with name '{createBrandDto.Name}' already exists");
                    }

                    var brand = new Brand
                    {
                        Name = createBrandDto.Name.Trim(),
                        Country = createBrandDto.Country?.Trim(),
                        CreatedAt = DateTime.UtcNow
                    };

                    _context.Brands.Add(brand);
                    await _context.SaveChangesAsync();

                    var brandDto = new BrandDto
                    {
                        Id = brand.Id,
                        Name = brand.Name,
                        Country = brand.Country,
                        CreatedAt = brand.CreatedAt,
                        CarCount = 0
                    };

                    return CreatedAtAction(nameof(GetBrand), new { id = brand.Id }, brandDto);
                }
                catch (Exception ex)
                {
                    return StatusCode(500, $"Internal server error: {ex.Message}");
                }
            }

            // PUT: api/brands/5
            [HttpPut("{id}")]
            public async Task<IActionResult> UpdateBrand(int id, CreateBrandDto updateBrandDto)
            {
                try
                {
                    if (string.IsNullOrWhiteSpace(updateBrandDto.Name))
                    {
                        return BadRequest("Brand name is required");
                    }

                    var brand = await _context.Brands.FindAsync(id);
                    if (brand == null)
                    {
                        return NotFound($"Brand with ID {id} not found");
                    }

                    // Check if another brand already has this name
                    var existingBrand = await _context.Brands
                        .FirstOrDefaultAsync(b => b.Name.ToLower() == updateBrandDto.Name.ToLower() && b.Id != id);

                    if (existingBrand != null)
                    {
                        return Conflict($"Brand with name '{updateBrandDto.Name}' already exists");
                    }

                    brand.Name = updateBrandDto.Name.Trim();
                    brand.Country = updateBrandDto.Country?.Trim();

                    await _context.SaveChangesAsync();

                    return NoContent();
                }
                catch (Exception ex)
                {
                    return StatusCode(500, $"Internal server error: {ex.Message}");
                }
            }

            // DELETE: api/brands/5
            [HttpDelete("{id}")]
            public async Task<IActionResult> DeleteBrand(int id)
            {
                try
                {
                    var brand = await _context.Brands
                        .Include(b => b.Cars)
                        .FirstOrDefaultAsync(b => b.Id == id);

                    if (brand == null)
                    {
                        return NotFound($"Brand with ID {id} not found");
                    }

                    // Delete associated car images
                    foreach (var car in brand.Cars)
                    {
                        if (!string.IsNullOrEmpty(car.ImagePath))
                        {
                            var imagePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", car.ImagePath.TrimStart('/'));
                            if (System.IO.File.Exists(imagePath))
                            {
                                System.IO.File.Delete(imagePath);
                            }
                        }
                    }

                    _context.Brands.Remove(brand);
                    await _context.SaveChangesAsync();

                    return NoContent();
                }
                catch (Exception ex)
                {
                    return StatusCode(500, $"Internal server error: {ex.Message}");
                }
            }
        }

    
}
