using System;
using System.Collections.Generic;
using System.Text;

namespace Eunha.Domain.Interfaces
{
    public interface IProductRepository
    {
        Task<List<Category>> GetCategoriesAsync();
        Task<bool> CategoryExistAsync(int id);
        void AddCategory(Category item);
        Task<List<Product>> SearchAsync(string? text, int? categoryId, string? size, string? colour, decimal? maxPrice, int page);
        Task<Product?> GetByIdAsync(int id);
        void AddProduct(Product item);
        Task<ProductVariant?> GetVariantAsync(int productId, string size, string colour);
        void AddVariant(ProductVariant item);
        Task SaveAsync();
    }
}
