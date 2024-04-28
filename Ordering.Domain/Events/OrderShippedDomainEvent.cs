using Ecommerce.Ordering.Domain.AggregatesModel.OrderAggregate;
using MediatR;

namespace Ecommerce.Ordering.Domain.Events;

public class OrderShippedDomainEvent : INotification
{
    public Order Order { get; }

    public OrderShippedDomainEvent(Order order)
    {
        Order = order;
    }
}
