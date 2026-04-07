using StorefrontSystem.Entity.OrderAggregate;

namespace StorefrontSystem.Data.Specifications
{
    public class OrderByPaymentIntentIdSpecification : BaseSpecification<Order>
    {
        public OrderByPaymentIntentIdSpecification(string paymentIntentId) 
            : base(o => o.PaymentIntentId == paymentIntentId) { }
    }
}