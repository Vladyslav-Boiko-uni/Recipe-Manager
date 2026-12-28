namespace RecipeManager.Enums;

public enum RecipeWriteStatus
{
    Success,
    NotFound,
    CategoryNotFound,
    IngredientNotFound,
    InvalidQuantity,
    DuplicateIngredient,
    InvalidData
}