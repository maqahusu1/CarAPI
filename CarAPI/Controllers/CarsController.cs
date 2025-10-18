namespace CarAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CarsController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _environment;

        public CarsController(ApplicationDbContext context, IWebHostEnvironment environment)
        {
            _context = context;
            _environment = environment;
        }

        // GET: api/cars
        [HttpGet]
        public async Task<ActionResult<IEnumerable<CarDto>>> GetCars()
        {
            try
            {
                var cars = await _context.Cars
                    .Include(c => c.Brand)
                    .Select(c => new CarDto
                    {
                        Id = c.Id,
                        Model = c.Model,
                        Year = c.Year,
                        Color = c.Color,
                        Price = c.Price,
                        BrandId = c.BrandId,
                        BrandName = c.Brand.Name,
                        ImagePath = c.ImagePath,
                        CreatedAt = c.CreatedAt,
                        ImageUrl = c.ImagePath != null ? $"{Request.Scheme}://{Request.Host}/{c.ImagePath}" : null
                    })
                    .ToListAsync();

                return Ok(cars);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        // GET: api/cars/5
        [HttpGet("{id}")]
        public async Task<ActionResult<CarDto>> GetCar(int id)
        {
            try
            {
                var car = await _context.Cars
                    .Include(c => c.Brand)
                    .FirstOrDefaultAsync(c => c.Id == id);

                if (car == null)
                {
                    return NotFound($"Car with ID {id} not found");
                }

                var carDto = new CarDto
                {
                    Id = car.Id,
                    Model = car.Model,
                    Year = car.Year,
                    Color = car.Color,
                    Price = car.Price,
                    BrandId = car.BrandId,
                    BrandName = car.Brand.Name,
                    ImagePath = car.ImagePath,
                    CreatedAt = car.CreatedAt,
                    ImageUrl = car.ImagePath != null ? $"{Request.Scheme}://{Request.Host}/{car.ImagePath}" : null
                };

                return Ok(carDto);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        // POST: api/cars
        [HttpPost]
        public async Task<ActionResult<CarDto>> CreateCar([FromForm] CreateCarDto createCarDto, IFormFile? image)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(createCarDto.Model))
                {
                    return BadRequest("Car model is required");
                }

                if (createCarDto.Year < 1900 || createCarDto.Year > DateTime.Now.Year + 1)
                {
                    return BadRequest("Invalid year");
                }

                if (createCarDto.Price <= 0)
                {
                    return BadRequest("Price must be greater than 0");
                }

                // Check if brand exists
                var brand = await _context.Brands.FindAsync(createCarDto.BrandId);
                if (brand == null)
                {
                    return BadRequest("Invalid brand ID");
                }

                string? imagePath = null;
                if (image != null)
                {
                    // Validate file type
                    var allowedExtensions = new[] { ".jpg", ".jpeg", ".png" };
                    var fileExtension = Path.GetExtension(image.FileName).ToLowerInvariant();
                    if (!allowedExtensions.Contains(fileExtension))
                    {
                        return BadRequest("Only JPG, JPEG, and PNG images are allowed");
                    }

                    // Validate file size (max 5MB)
                    if (image.Length > 5 * 1024 * 1024)
                    {
                        return BadRequest("Image size must be less than 5MB");
                    }

                    // Create uploads directory if it doesn't exist
                    var uploadsDir = Path.Combine(_environment.WebRootPath, "uploads");
                    if (!Directory.Exists(uploadsDir))
                    {
                        Directory.CreateDirectory(uploadsDir);
                    }

                    // Generate unique filename
                    var fileName = $"{Guid.NewGuid()}{fileExtension}";
                    imagePath = Path.Combine("uploads", fileName);

                    // Save file
                    var filePath = Path.Combine(_environment.WebRootPath, imagePath);
                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await image.CopyToAsync(stream);
                    }
                }

                var car = new Car
                {
                    Model = createCarDto.Model.Trim(),
                    Year = createCarDto.Year,
                    Color = createCarDto.Color?.Trim(),
                    Price = createCarDto.Price,
                    BrandId = createCarDto.BrandId,
                    ImagePath = imagePath,
                    CreatedAt = DateTime.UtcNow
                };

                _context.Cars.Add(car);
                await _context.SaveChangesAsync();

                var carDto = new CarDto
                {
                    Id = car.Id,
                    Model = car.Model,
                    Year = car.Year,
                    Color = car.Color,
                    Price = car.Price,
                    BrandId = car.BrandId,
                    BrandName = brand.Name,
                    ImagePath = car.ImagePath,
                    CreatedAt = car.CreatedAt,
                    ImageUrl = car.ImagePath != null ? $"{Request.Scheme}://{Request.Host}/{car.ImagePath}" : null
                };

                return CreatedAtAction(nameof(GetCar), new { id = car.Id }, carDto);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        // PUT: api/cars/5
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateCar(int id, [FromForm] CreateCarDto updateCarDto, IFormFile? image)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(updateCarDto.Model))
                {
                    return BadRequest("Car model is required");
                }

                if (updateCarDto.Year < 1900 || updateCarDto.Year > DateTime.Now.Year + 1)
                {
                    return BadRequest("Invalid year");
                }

                if (updateCarDto.Price <= 0)
                {
                    return BadRequest("Price must be greater than 0");
                }

                var car = await _context.Cars.FindAsync(id);
                if (car == null)
                {
                    return NotFound($"Car with ID {id} not found");
                }

                // Check if brand exists
                var brand = await _context.Brands.FindAsync(updateCarDto.BrandId);
                if (brand == null)
                {
                    return BadRequest("Invalid brand ID");
                }

                string? oldImagePath = car.ImagePath;
                string? newImagePath = null;

                if (image != null)
                {
                    // Validate file type
                    var allowedExtensions = new[] { ".jpg", ".jpeg", ".png" };
                    var fileExtension = Path.GetExtension(image.FileName).ToLowerInvariant();
                    if (!allowedExtensions.Contains(fileExtension))
                    {
                        return BadRequest("Only JPG, JPEG, and PNG images are allowed");
                    }

                    // Validate file size (max 5MB)
                    if (image.Length > 5 * 1024 * 1024)
                    {
                        return BadRequest("Image size must be less than 5MB");
                    }

                    // Create uploads directory if it doesn't exist
                    var uploadsDir = Path.Combine(_environment.WebRootPath, "uploads");
                    if (!Directory.Exists(uploadsDir))
                    {
                        Directory.CreateDirectory(uploadsDir);
                    }

                    // Generate unique filename
                    var fileName = $"{Guid.NewGuid()}{fileExtension}";
                    newImagePath = Path.Combine("uploads", fileName);

                    // Save file
                    var filePath = Path.Combine(_environment.WebRootPath, newImagePath);
                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await image.CopyToAsync(stream);
                    }

                    car.ImagePath = newImagePath;
                }

                car.Model = updateCarDto.Model.Trim();
                car.Year = updateCarDto.Year;
                car.Color = updateCarDto.Color?.Trim();
                car.Price = updateCarDto.Price;
                car.BrandId = updateCarDto.BrandId;

                await _context.SaveChangesAsync();

                // Delete old image if it was replaced
                if (image != null && !string.IsNullOrEmpty(oldImagePath))
                {
                    var oldFilePath = Path.Combine(_environment.WebRootPath, oldImagePath.TrimStart('/'));
                    if (System.IO.File.Exists(oldFilePath))
                    {
                        System.IO.File.Delete(oldFilePath);
                    }
                }

                return NoContent();
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        // DELETE: api/cars/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCar(int id)
        {
            try
            {
                var car = await _context.Cars.FindAsync(id);
                if (car == null)
                {
                    return NotFound($"Car with ID {id} not found");
                }

                // Delete image file if exists
                if (!string.IsNullOrEmpty(car.ImagePath))
                {
                    var imagePath = Path.Combine(_environment.WebRootPath, car.ImagePath.TrimStart('/'));
                    if (System.IO.File.Exists(imagePath))
                    {
                        System.IO.File.Delete(imagePath);
                    }
                }

                _context.Cars.Remove(car);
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
