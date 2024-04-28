using System.ComponentModel.DataAnnotations;

namespace Ecommerce.CatalogComponent.Model;

public class CatalogBrand
{
    public int Id { get; set; }

    [Required]
    public string Brand { get; set; }
}
