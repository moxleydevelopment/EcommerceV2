namespace Ecommerce.CatalogComponent.IntegrationEvents.Events;

public record ConfirmedOrderStockItem(int ProductId, bool HasStock);
