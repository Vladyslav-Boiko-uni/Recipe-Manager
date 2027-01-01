namespace RecipeManager.Helpers;

public static class IngredientScaler
{
    public static decimal CalculateFactor(
        int originalServings,
        int newServings)
    {
        if (originalServings <= 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(originalServings),
                "Pocet porcii musi byt vacsi ako 0.");
        }

        if (newServings <= 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(newServings),
                "Pocet porcii musi byt vacsi ako 0.");
        }

        decimal factor = (decimal)newServings / originalServings;

        return factor;
    }

    public static decimal ScaleQuantity(
        decimal originalQuantity,
        decimal factor)
    {
        if (!IngredientQuantityValidator.IsValid(originalQuantity))
        {
            throw new ArgumentOutOfRangeException(
                nameof(originalQuantity),
                "Povodne mnozstvo ingrediencie je neplatne.");
        }

        if (factor <= 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(factor),
                "Koeficient musi byt vacsi ako 0.");
        }

        decimal newQuantity = originalQuantity * factor;

        decimal roundedQuantity = Math.Round(
            newQuantity,
            2,
            MidpointRounding.AwayFromZero);

        if (!IngredientQuantityValidator.IsValid(roundedQuantity))
        {
            throw new InvalidOperationException(
                "Prepocitane mnozstvo musi byt od 0.01 do 99999999.99.");
        }

        return roundedQuantity;
    }
}