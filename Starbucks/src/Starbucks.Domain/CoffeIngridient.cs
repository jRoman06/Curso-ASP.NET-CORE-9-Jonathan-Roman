namespace Starbucks.Domain;

public class CoffeeIngredient : BaseEntity
{
    public Guid IngredientId { get; set; }
    public Guid CoffeeId { get; set; }
}
