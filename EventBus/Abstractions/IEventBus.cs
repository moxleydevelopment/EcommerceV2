using Ecommerce.EventBus.Events;
using System.Threading.Tasks;

namespace Ecommerce.EventBus.Abstractions;

public interface IEventBus
{
    Task PublishAsync(IntegrationEvent @event);
}
