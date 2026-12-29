using Eunha.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Eunha.Domain.Interfaces
{
    public interface IOrderRepository
    {
        Task<List<Order>> Getall();
        Task<Order>GetById(int id);
        Task Create(Order order);
        Task Update(Order order);
        Task Delete (Order order );
    }
}
