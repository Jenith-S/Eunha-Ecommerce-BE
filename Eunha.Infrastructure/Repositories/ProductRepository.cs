using Microsoft.EntityFrameworkCore;
using Eunha.Domain.Entities;
using Eunha.Domain.Interfaces;
using Eunha.Infrastructure.Data;
using System;
using System.Collections.Generic;
using System.Text;

namespace Eunha.Infrastructure.Repositories
{
  
        public class ProductRepository : IProductRepository
        {
            private readonly AppDbContext dbcontext;

            public ProductRepository(AppDbContext dbcontext)
            {
                this.dbcontext = dbcontext;
            }

        public async Task<List<Product>> GetAll()
        {
            return await dbcontext.Products10.ToListAsync();
        }

        public async Task<Product?> GetById(int id)
            {
                return await dbcontext.Products10
                    .FirstOrDefaultAsync(p => p.Id == id);
            }

            public async Task Add(Product product)
            {
                await dbcontext.Products10.AddAsync(product);

                await dbcontext.SaveChangesAsync();
            }

            public async Task Update(Product product)
            {
                dbcontext.Products10.Update(product);

                await dbcontext.SaveChangesAsync();
            }

            public async Task Delete(Product product)
            {
                dbcontext.Products10.Remove(product);

                await dbcontext.SaveChangesAsync();
            }
        }
    }


