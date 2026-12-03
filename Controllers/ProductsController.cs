using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PMS_API.Data;
using PMS_API.Models;

namespace PMS_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController : ControllerBase
    {
        private const long MaxImageBytes = 5 * 1024 * 1024;
        private static readonly HashSet<string> AllowedExtensions = new(StringComparer.OrdinalIgnoreCase)
        {
            ".jpg", ".jpeg", ".png", ".webp"
        };

        private readonly AppDbContext _context;
        private readonly IWebHostEnvironment _env;

        public ProductsController(AppDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Product>>> GetProducts()
        {
            var products = await _context.Products.OrderByDescending(p => p.Id).ToListAsync();
            return Ok(products);
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<Product>> GetProduct(int id)
        {
            var product = await _context.Products.FindAsync(id);
            if (product == null)
            {
                return NotFound("Product not found");
            }
            return Ok(product);
        }

        [HttpPost]
        public async Task<ActionResult<Product>> CreateProduct([FromForm] Product product, IFormFile? photo)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            if (photo == null || photo.Length == 0)
            {
                return BadRequest("Product image is required");
            }

            string? validationError = ValidateImage(photo);
            if (validationError != null)
            {
                return BadRequest(validationError);
            }

            string savedRelativePath = await SaveImageAsync(photo);
            product.Image = savedRelativePath;

            try
            {
                _context.Products.Add(product);
                await _context.SaveChangesAsync();
            }
            catch
            {
                DeleteImageIfExists(savedRelativePath);
                throw;
            }

            return CreatedAtAction(nameof(GetProduct), new { id = product.Id }, product);
        }

        [HttpPut("{id:int}")]
        public async Task<ActionResult<Product>> UpdateProduct(int id, [FromForm] Product updatedProduct, IFormFile? photo)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var existing = await _context.Products.FindAsync(id);
            if (existing == null)
            {
                return NotFound("Product not found");
            }

            string? newRelativePath = null;
            if (photo != null && photo.Length > 0)
            {
                string? validationError = ValidateImage(photo);
                if (validationError != null)
                {
                    return BadRequest(validationError);
                }
                newRelativePath = await SaveImageAsync(photo);
            }

            string? oldRelativePath = existing.Image;
            existing.Title = updatedProduct.Title;
            existing.Description = updatedProduct.Description;
            existing.Price = updatedProduct.Price;
            existing.Quantity = updatedProduct.Quantity;
            existing.Status = updatedProduct.Status;
            if (newRelativePath != null)
            {
                existing.Image = newRelativePath;
            }

            try
            {
                await _context.SaveChangesAsync();
                if (newRelativePath != null && !string.IsNullOrWhiteSpace(oldRelativePath))
                {
                    DeleteImageIfExists(oldRelativePath);
                }
            }
            catch
            {
                if (newRelativePath != null)
                {
                    DeleteImageIfExists(newRelativePath);
                }
                throw;
            }

            return Ok(existing);
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteProduct(int id)
        {
            var existing = await _context.Products.FindAsync(id);
            if (existing == null)
            {
                return NotFound("Product not found");
            }

            string? imagePath = existing.Image;
            _context.Products.Remove(existing);
            await _context.SaveChangesAsync();

            if (!string.IsNullOrWhiteSpace(imagePath))
            {
                DeleteImageIfExists(imagePath);
            }

            return Ok("Product deleted successfully");
        }

        private static string? ValidateImage(IFormFile file)
        {
            if (file.Length > MaxImageBytes)
            {
                return "Maximum image size is 5 MB.";
            }

            string ext = Path.GetExtension(file.FileName);
            if (string.IsNullOrWhiteSpace(ext) || !AllowedExtensions.Contains(ext))
            {
                return "Only JPG, JPEG, PNG and WEBP images are allowed.";
            }

            return null;
        }

        private async Task<string> SaveImageAsync(IFormFile file)
        {
            string webRoot = _env.WebRootPath ?? Path.Combine(Directory.GetCurrentDirectory(), "wwwroot");
            string uploadsDir = Path.Combine(webRoot, "uploads");
            Directory.CreateDirectory(uploadsDir);

            string ext = Path.GetExtension(file.FileName).ToLowerInvariant();
            string fileName = $"{Guid.NewGuid():N}{ext}";
            string fullPath = Path.Combine(uploadsDir, fileName);

            await using var stream = new FileStream(fullPath, FileMode.Create);
            await file.CopyToAsync(stream);

            return $"/uploads/{fileName}";
        }

        private void DeleteImageIfExists(string relativePath)
        {
            string normalized = relativePath.Replace('\\', '/').TrimStart('/');
            if (!normalized.StartsWith("uploads/", StringComparison.OrdinalIgnoreCase))
            {
                return;
            }

            string webRoot = _env.WebRootPath ?? Path.Combine(Directory.GetCurrentDirectory(), "wwwroot");
            string uploadsDir = Path.GetFullPath(Path.Combine(webRoot, "uploads"));
            string fullPath = Path.GetFullPath(Path.Combine(webRoot, normalized.Replace('/', Path.DirectorySeparatorChar)));

            if (!fullPath.StartsWith(uploadsDir + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase))
            {
                return;
            }

            if (System.IO.File.Exists(fullPath))
            {
                System.IO.File.Delete(fullPath);
            }
        }
    }
}
