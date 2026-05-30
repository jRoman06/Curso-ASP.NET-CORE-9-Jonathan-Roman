namespace Starbucks.Domain;

public class Category : BaseEntity
{
    public int id { get; set; }
    public required string Name { get; set; }
    public string? Description { get; set; }
}