using Microsoft.AspNetCore.Identity;

namespace TwinandTwinkle.Models.Interfaces
{
    public interface IAdminService
    {

        Task<IEnumerable<Product>> GetAllProductsAsync();
        Task<Product> GetProductByIdAsync(int productId);
        Task AddProductAsync(Product product, IFormFile imageFile, List<IFormFile> GalleryFiles);
        Task UpdateProductAsync(Product product, IFormFile imageFile, List<IFormFile> GalleryFiles);
        Task DeleteProductAsync(int productId);
    }
}
