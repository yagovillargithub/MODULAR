using System.ComponentModel.DataAnnotations;

namespace ModularKitchen.Data;

public class Category
{
    public int Id { get; set; }

    [MaxLength(80)]
    public string Name { get; set; } = "";

    [MaxLength(80)]
    public string Slug { get; set; } = "";

    public List<Product> Products { get; set; } = new();
}

public class Tag
{
    public int Id { get; set; }

    [MaxLength(60)]
    public string Label { get; set; } = "";

    [MaxLength(20)]
    public string Color { get; set; } = "#f08125";

    [MaxLength(20)]
    public string TextColor { get; set; } = "#ffffff";

    public List<Product> Products { get; set; } = new();
}

public class Product
{
    public int Id { get; set; }

    [MaxLength(160)]
    public string Name { get; set; } = "";

    [MaxLength(400)]
    public string Description { get; set; } = "";

    public decimal Price { get; set; }

    [MaxLength(400)]
    public string ImageUrl { get; set; } = "";

    public int Stock { get; set; }

    public int CategoryId { get; set; }
    public Category? Category { get; set; }

    public List<Tag> Tags { get; set; } = new();

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
