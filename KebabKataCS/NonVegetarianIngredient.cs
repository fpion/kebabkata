namespace KebabKataCS;

public abstract class NonVegetarianIngredient : Ingredient
{
    public bool IsVegatarian()
    {
        return false;
    }
}