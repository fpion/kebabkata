namespace KebabKataCS;

public class Kebab(params Ingredient[] ingredients)
{
    public bool IsVegatarian()
    {
        return ingredients.All(ingredient => ingredient.IsVegatarian());
    }
}