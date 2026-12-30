using System;
using System.Collections.Generic;
using System.Text;

namespace Eunha.Infrastructure.Repositories
{
    public class ProductRepository
    {
        private readonly AppDbContext dbcontext;
        public ProductRepository(AppDbContext dbcontext) { dbcontext = dbcontext; }
        public async Task<List<Category>> GetCategoriesAsync()
        {
            return await dbcontext.Categories.ToListAsync();
        }
        public async Task<bool> CategoryExistsAsync(int id)
        {
            return await dbcontext.Categories.AnyAsync(c => c.Id == id);
        }
        public void AddCategory(Category item)
        {
            dbcontext.Categories.Add(item);
        }
        public async Task<List<Product>> SearchAsync(string? text, int? categoryId, string? size,
            string? colour, decimal? maxPrice, int page)
        {
            var query = _db.Products.Include(p => p.Category).Include(p => p.Variants)
                .Where(p => p.IsActive);
            if (!string.IsNullOrEmpty(text)) query = query.Where(p => p.Name.Contains(text));
            if (categoryId != null) query = query.Where(p => p.CategoryId == categoryId);
            if (!string.IsNullOrEmpty(size))
                query = query.Where(p => p.Variants.Any(v => v.Size == size));
            if (!string.IsNullOrEmpty(colour))
                query = query.Where(p => p.Variants.Any(v => v.Colour == colour));
            if (maxPrice != null) query = query.Where(p => p.Price <= maxPrice);
            if (page < 1) page = 1;
            return await query.OrderBy(p => p.Id).Skip((page - 1) * 12).Take(12).ToListAsync();
        }
        public async Task<Product?> GetByIdAsync(int id)
        {
            return await dbContext.Products.Include(p => p.Category).Include(p => p.Variants)
                .FirstOrDefaultAsync(p => p.Id == id && p.IsActive);
        }
        public void AddProduct(Product item)
        {
            dbcontext.Products.Add(item);
        }
        public async Task<ProductVariant?> GetVariantAsync(int productId, string size, string colour)
        {
            return await dbcontext.Variants.FirstOrDefaultAsync(v =>
                v.ProductId == productId && v.Size == size && v.Colour == colour);
        }
        public void AddVariant(ProductVariant item)
        {
            dbcontext.Variants.Add(item);
        }
        public async Task SaveAsync()
        {
            await dbcontext.SaveChangesAsync();
        }
    }
}
