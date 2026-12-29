using Eunha.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Eunha.Domain.Interfaces;
using Eunha.Infrastructure.Data;
using System;
using System.Collections.Generic;
using System.Text;

namespace Eunha.Infrastructure.Repositories
{
    public class OrderRepository: IOrderRepository
    {
        private readonly AppDbContext dbContext;

        public OrderRepository(AppDbContext dbContext)
        {
            this.dbContext = dbContext;
        }

        public async Task Create(Order order)
        {
           await dbContext.Orders10.AddAsync(order);
           await dbContext.SaveChangesAsync();
        }

        public async Task Delete(Order order)
        {
            dbContext.Orders10.Remove(order);
            await dbContext.SaveChangesAsync();
        }

        public async Task<List<Order>> Getall()
        {
            return await dbContext.Orders10.ToListAsync();
        }

        public  async Task<Order> GetById(int id)
        {
            return await dbContext.Orders10.FindAsync(id);
        }

        public async Task Update(Order order)
        {
           dbContext.Orders10.Update(order);
            await dbContext.SaveChangesAsync();
        }
    }
}
