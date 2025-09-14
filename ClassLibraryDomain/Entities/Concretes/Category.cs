using ClassLibrary.Domain.Entities.Abstracts;

namespace ClassLibrary.Domain.Entities.Concretes;

public class Category : BaseEntity
{
    public string? Name { get; set; }

    public ICollection<Product>? Products { get; set; }
}
