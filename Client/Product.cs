namespace Client;

public sealed record Category(int Id, string Name);
public sealed record Product(int Id, string Name, decimal Price, int Stock, Category Category)
{
    public bool IsValid() => Id > 0 && !string.IsNullOrWhiteSpace(Name)
        && Price >= 0 && Stock >= 0 && Category is { Id: > 0 }
        && !string.IsNullOrWhiteSpace(Category.Name);
}
