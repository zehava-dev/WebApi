using Enitity.Models;
using Repository;
using System;
using System.Collections.Generic;
using System.Text;

namespace Service
{
    public class OrderService : IOrderService
    {

        IOrderRepository repository;
        public OrderService(IOrderRepository repository)
        {
            this.repository = repository;
        }

        public async Task<Order> Get(int id)
        {

            return await repository.Get(id);
        }
        public async Task<Order> Post(Order order)
        {
            return await repository.Post(order);
        }
    }
}

