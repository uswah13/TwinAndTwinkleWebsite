using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using System.Collections.Generic;
using System.Linq;
using TwinandTwinkle.Data;
using TwinandTwinkle.Models;
using TwinandTwinkle.Models.Interfaces;

namespace TwinandTwinkle.Services
{
    public class AdminService : IAdminService
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _env;

        public AdminService(ApplicationDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }

        public async Task<IEnumerable<Product>> GetAllProductsAsync()
        {
            return await _context.Products.ToListAsync();
        }

        public async Task<Product> GetProductByIdAsync(int productId)
        {
            return await _context.Products.FindAsync(productId);
        }

        public async Task AddProductAsync(Product product, IFormFile mainImage, List<IFormFile> galleryFiles)
        {
            
            var uploads = Path.Combine(_env.WebRootPath, "images");
            if (!Directory.Exists(uploads))
                Directory.CreateDirectory(uploads);


            
            if (mainImage != null)
            {
                var fileName = Guid.NewGuid() + Path.GetExtension(mainImage.FileName);
                var filePath = Path.Combine(uploads, fileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await mainImage.CopyToAsync(stream);
                }

                product.ImageUrl = "/images/" + fileName;
            }

            
            var galleryList = new List<string>();
            if (galleryFiles != null && galleryFiles.Count > 0)
            {
                foreach (var file in galleryFiles)
                {
                    var fileName = Guid.NewGuid() + Path.GetExtension(file.FileName);
                    var filePath = Path.Combine(uploads, fileName);

                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await file.CopyToAsync(stream);
                    }

                    galleryList.Add("/images/" + fileName);
                }
                if (galleryList.Any())
                {
                    product.ImageUrl = galleryList.First();
                }
            }
            

            product.GalleryImages = JsonConvert.SerializeObject(galleryList);

            _context.Products.Add(product);
            await _context.SaveChangesAsync();
        }



        public async Task UpdateProductAsync(Product product, IFormFile mainImage, List<IFormFile> galleryFiles)
        {
            var existing = await _context.Products.FindAsync(product.Id);
            if (existing == null) return;

            existing.Name = product.Name;
            existing.Price = product.Price;
            existing.Description = product.Description;

            var uploads = Path.Combine(_env.WebRootPath, "images");
            if (!Directory.Exists(uploads))
                Directory.CreateDirectory(uploads);

            
            if (mainImage != null)
            {
                var fileName = Guid.NewGuid() + Path.GetExtension(mainImage.FileName);
                var filePath = Path.Combine(uploads, fileName);
                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await mainImage.CopyToAsync(stream);
                }
                existing.ImageUrl = "/images/" + fileName;
            }

            
            var galleryList = !string.IsNullOrEmpty(existing.GalleryImages)
                ? JsonConvert.DeserializeObject<List<string>>(existing.GalleryImages)
                : new List<string>();

            if (galleryFiles != null && galleryFiles.Count > 0)
            {
                foreach (var file in galleryFiles)
                {
                    var fileName = Guid.NewGuid() + Path.GetExtension(file.FileName);
                    var filePath = Path.Combine(uploads, fileName);
                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await file.CopyToAsync(stream);
                    }
                    galleryList.Add("/images/" + fileName);
                }

                
                if (mainImage == null && galleryList.Any())
                {
                    existing.ImageUrl = galleryList.First();
                }
            }

            existing.GalleryImages = JsonConvert.SerializeObject(galleryList);

            _context.Products.Update(existing);
            await _context.SaveChangesAsync();
        }



        public async Task DeleteProductAsync(int productId)
        {
            var product = await _context.Products.FindAsync(productId);
            if (product != null)
            {
                _context.Products.Remove(product);
                await _context.SaveChangesAsync();
            }
        }
    }
}

