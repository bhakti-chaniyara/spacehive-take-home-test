using System;
using System.Collections.Generic;
using StorefrontSystem.Entity;

namespace StorefrontSystem.Business.Interfaces
{
    public interface IOrderService
    {
        Order Create(Order order, bool simulatePaymentSuccess = true);

        Order? GetById(Guid id);

        IEnumerable<Order> GetAll();
    }
}
