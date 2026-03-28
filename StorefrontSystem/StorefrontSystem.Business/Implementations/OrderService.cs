using System;
using System.Collections.Generic;
using System.Linq;
using StorefrontSystem.Business.Interfaces;
using StorefrontSystem.Data;
using StorefrontSystem.Entity;

namespace StorefrontSystem.Business.Implementations
{
    public class OrderService : IOrderService
    {
        // Create an order and simulate a payment flow. The payment result is controlled by
        // the simulatePaymentSuccess parameter for testing/failure scenarios.
        public Order Create(Order order, bool simulatePaymentSuccess = true)
        {
            if (order == null) throw new ArgumentNullException(nameof(order));

            // Basic validation
            if (!order.Items.Any())
            {
                order.Status = Core.OrderStatus.Failed;
                return order;
            }

            lock (DataStore.OrdersLock)
            {
                order.CreatedAt = DateTime.UtcNow;
                order.Status = Core.OrderStatus.Pending;
                DataStore.Orders.Add(order);
            }

            // Mock payment processing
            bool paid = simulatePaymentSuccess;

            lock (DataStore.OrdersLock)
            {
                var stored = DataStore.Orders.FirstOrDefault(o => o.Id == order.Id);
                if (stored != null)
                {
                    stored.Status = paid ? Core.OrderStatus.Paid : Core.OrderStatus.Failed;
                }
            }

            return order;
        }

        public Order? GetById(Guid id)
        {
            lock (DataStore.OrdersLock)
            {
                return DataStore.Orders.FirstOrDefault(o => o.Id == id);
            }
        }

        public IEnumerable<Order> GetAll()
        {
            lock (DataStore.OrdersLock)
            {
                return DataStore.Orders.ToList();
            }
        }
    }
}
