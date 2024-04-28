using Ecommerce.Ordering.Domain.AggregatesModel.OrderAggregate;
using MediatR;

namespace Ecommerce.Ordering.Domain.Events;

public class OrderCancelledDomainEvent : INotification
{
    public Order Order { get; }

    public OrderCancelledDomainEvent(Order order)
    {
        Order = order;
    }
}

