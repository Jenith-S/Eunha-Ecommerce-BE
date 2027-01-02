using Eunha.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Eunha.Infrastructure.Data
{
    public class AppDbContext : DbContext
    {
      
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }
        public DbSet<Product> Products10 { get; set; }
        public DbSet<ProductVariant> ProductVariants10 { get; set; }
        public DbSet<Category> Categories10 { get; set; }
    }
}
