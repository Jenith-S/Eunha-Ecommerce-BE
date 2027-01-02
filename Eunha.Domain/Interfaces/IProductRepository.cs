using Eunha.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Eunha.Domain.Interfaces
{
    public interface IProductRepository
    {
        Task<List<Product>> GetAll();

        Task<Product?> GetById(int id);

        Task Add(Product product);

        Task Update(Product product);

        Task Delete(Product product);
    }
}
