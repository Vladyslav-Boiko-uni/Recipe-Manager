namespace RecipeManager.Helpers;

public static class IngredientQuantityValidator
{
    public const decimal MinQuantity = 0.01m;
    public const decimal MaxQuantity = 99999999.99m;

    public static bool IsValid(decimal quantity)
    {
        return quantity >= MinQuantity &&
               quantity <= MaxQuantity &&
               quantity == Math.Round(quantity, 2);
    }
}