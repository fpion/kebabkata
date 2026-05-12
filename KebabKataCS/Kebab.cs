namespace KebabKataCS;

public class Kebab(params Ingredient[] ingredients)
{
    private List<Ingredient> _ingredients = ingredients.ToList();
    
    public bool IsVegatarian()
    {
        return _ingredients.All(ingredient => ingredient.IsVegatarian());
    }

   
}