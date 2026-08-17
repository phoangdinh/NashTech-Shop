namespace NashTech.Shop.Domain.Catalog;

public sealed class Category
{
    private Category()
    {
    }

    public Category(string name, string slug)
    {
        Name = name;
        Slug = slug;
    }

    public int Id { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public string Slug { get; private set; } = string.Empty;
}
