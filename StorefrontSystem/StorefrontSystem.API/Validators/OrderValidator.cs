using FluentValidation;
using StorefrontSystem.Entity;
using StorefrontSystem.Entity.OrderAggregate;

namespace StorefrontSystem.API.Validators
{
    public class OrderItemValidator : AbstractValidator<OrderItem>
    {
        //public OrderItemValidator()
        //{
        //    RuleFor(x => x.ProductId)
        //        .NotEmpty().WithMessage("ProductId is required");

        //    RuleFor(x => x.ProductName)
        //        .NotEmpty().WithMessage("ProductName is required")
        //        .MaximumLength(200);

        //    RuleFor(x => x.UnitPrice)
        //        .GreaterThanOrEqualTo(0).WithMessage("UnitPrice must be non-negative");

        //    RuleFor(x => x.Quantity)
        //        .GreaterThan(0).WithMessage("Quantity must be at least 1");
        //}
    }

    public class OrderValidator : AbstractValidator<Order>
    {
        //public OrderValidator()
        //{
        //    RuleFor(x => x.CustomerName)
        //        .NotEmpty().WithMessage("CustomerName is required")
        //        .MaximumLength(200);

        //    RuleFor(x => x.Items)
        //        .NotNull().WithMessage("Items collection is required")
        //        .NotEmpty().WithMessage("Order must contain at least one item");

        //    RuleForEach(x => x.Items)
        //        .SetValidator(new OrderItemValidator());

        //    RuleFor(x => x.TotalAmount)
        //        .GreaterThanOrEqualTo(0).WithMessage("TotalAmount must be non-negative");
        //}
    }
}
